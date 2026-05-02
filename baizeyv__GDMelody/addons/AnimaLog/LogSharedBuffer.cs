using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipes;
using System.Text;
using System.Xml;
using Godot;
using MuAaaa.Core.BBCode;
using MuaCore.addons.AnimaLog;
using MuaCore.scripts.LogKit;

namespace MuaCore.scripts;

public partial class LogSharedBuffer : Node
{
    public static LogSharedBuffer Instance { get; private set; }

    public override void _EnterTree()
    {
        Instance = this;
        _TCPEnterTree();
        SendCommand(LogConstant.CommandClearOnStartGame); // clear on start game
    }

    public void SendLog(LogJson logJson)
    {
        _TCPSendLog(logJson);
    }

    public void SendCommand(string msg)
    {
        _TCPSend(msg);
    }

    public override void _ExitTree()
    {
        _TCPExitTree();
    }

    #region TCP

    private StreamPeerTcp _client;

    private void _TCPEnterTree()
    {
        _client = new();
        _client.ConnectToHost("127.0.0.1", LogConstant.LogPort);
        GD.PrintRich($"[color=green]Connect To 127.0.0.1:{LogConstant.LogPort}[/color]");
    }

    private void _TCPExitTree()
    {
        _client?.DisconnectFromHost();
        _client?.Dispose();
    }

    private void _TCPSend(string msg)
    {
        _client?.Poll();
        // GD.Print("CLIENT STATUS A:" + _client.GetStatus());
        if (_client?.GetStatus() == StreamPeerTcp.Status.Connected)
        {
            LogStruct logStruct = new() { LogCommand = msg };
            var logJson = new LogJson(logStruct);
            _client.PutVar(logJson.Dictionarify());
            // var err = _client.PutData(msg.ToUtf8Buffer());
        }
        // GD.Print("CLIENT STATUS B:" + _client.GetStatus());
    }

    private void _TCPSendLog(LogJson logJson)
    {
        _client?.Poll();
        // GD.Print("CLIENT STATUS A:" + _client.GetStatus());
        if (_client?.GetStatus() == StreamPeerTcp.Status.Connected)
        {
            _client.PutVar(logJson.Dictionarify());
            // var err = _client.PutData(msg.ToUtf8Buffer());
        }
        // GD.Print("CLIENT STATUS B:" + _client.GetStatus());
    }

    #endregion

    /*
    #region UDP

    private PacketPeerUdp _udp;

    private void _UDPEnterTree()
    {
        _udp = new PacketPeerUdp();
        Error result = _udp.Bind(7374);
        if (result == Error.Ok)
        {
            // GD.Print("UDP OK");
        }
        else
        {
            // GD.Print("UDP " + result);
        }

        _udp.ConnectToHost("127.0.0.1", 7373);
    }

    private void _UDPExitTree()
    {
        _udp?.Close();
    }

    private void _UDPSend(string msg)
    {
        byte[] data = Encoding.UTF8.GetBytes(msg);
        Error result = _udp.PutPacket(data);
        if (result == Error.Ok)
        {
            // GD.Print("UDP SEND OK");
        }
        else
        {
            // GD.Print("UDP SEND " + result);
        }
    }

    #endregion
    */
}
