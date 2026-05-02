using System;
using System.IO.Pipes;
using System.Text;
using Godot;

namespace MuaCore.scripts;

public class GodotPipeServer
{
    private NamedPipeServerStream _pipeServer;

    private byte[] _buffer = new byte[1024];

    private Action<string> _callback;

    public void Setup(string pipeName, Action<string> callback = null)
    {
        _callback = callback;
        _pipeServer = new NamedPipeServerStream(pipeName, PipeDirection.InOut);

        _pipeServer.BeginWaitForConnection(OnClientConnected, null);
    }

    public void Dispose()
    {
        _pipeServer?.Close();
        _pipeServer?.Dispose();
    }

    private void OnClientConnected(IAsyncResult result)
    {
        try
        {
            _pipeServer.EndWaitForConnection(result);
            _pipeServer.BeginRead(_buffer, 0, _buffer.Length, OnDataReceived, null);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private void OnDataReceived(IAsyncResult result)
    {
        try
        {
            int bytesRead = _pipeServer.EndRead(result);
            if (bytesRead > 0)
            {
                string msg = Encoding.UTF8.GetString(_buffer, 0, bytesRead);
                _callback?.Invoke(msg);
                _pipeServer.BeginRead(_buffer, 0, _buffer.Length, OnDataReceived, null);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}

public class GodotPipeClient
{
    private NamedPipeClientStream _pipeClient;

    public void Setup(string pipeName)
    {
        _pipeClient = new(".", pipeName, PipeDirection.Out);
        _pipeClient.Connect();
    }

    public void Dispose()
    {
        _pipeClient?.Close();
        _pipeClient?.Dispose();
    }

    public void SendMessage(string msg)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(msg);
        _pipeClient.Write(bytes, 0, bytes.Length);
    }
}
