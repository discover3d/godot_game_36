using System;
using System.Diagnostics;
using Godot;
using Godot.Collections;
using MuaCore.scripts.LogKit;

namespace MuaCore.addons.AnimaLog;

[Tool]
public static class LogConstant
{
    public static readonly string CommandClearOnStartGame = "CLEAR_ON_START_GAME";

    /// <summary>
    /// * 在windows中如果无输出则
    /// ! 控制面板 -> 系统和安全 -> Windows Defender 防火墙 -> 左边的高级设置
    /// 在入站规则和出站规则分别进行以下操作
    /// 新建规则 -> Port -> TCP 特定端口 7373 -> -> 允许连接 -> 一直下一步随便起名字
    /// </summary>
    public static readonly ushort LogPort = 7373;
}

public class LogStruct
{
    /// <summary>
    /// * 日志内容
    /// </summary>
    public string LogContent;

    /// <summary>
    /// * 日志时间
    /// </summary>
    public DateTime LogTime;

    // now.ToString("yyyy-MM-dd HH:mm:ss");

    /// <summary>
    /// * 日志类型
    /// </summary>
    public LogType LogType;

    /// <summary>
    /// * 日志追踪栈
    /// </summary>
    public StackTrace LogStackTrace;

    /// <summary>
    /// * 日志命令
    /// </summary>
    public string LogCommand;
}

[Tool]
[Serializable]
public partial class LogJson : GodotObject
{
    /// <summary>
    /// * 日志内容
    /// </summary>
    public string LogContent;

    /// <summary>
    /// * 日志时间
    /// </summary>
    public string LogTime;

    // now.ToString("yyyy-MM-dd HH:mm:ss");

    /// <summary>
    /// * 日志类型
    /// </summary>
    public string LogType;

    /// <summary>
    /// * 日志追踪栈
    /// </summary>
    public string LogStackTrace;

    /// <summary>
    /// * 日志命令
    /// </summary>
    public string LogCommand;

    public LogJson() { }

    public LogJson(LogStruct logStruct)
    {
        LogTime = logStruct.LogTime.ToString("yyyy-MM-dd\nHH:mm:ss.fff");
        if (logStruct.LogStackTrace == null)
        {
            LogStackTrace = "No stack trace.";
        }
        else
        {
            var trace = logStruct.LogStackTrace;
            var stackString = "";
            if (trace != null)
            {
                bool isFirst = true;
                var frames = trace.GetFrames();
                foreach (var frame in frames)
                {
                    if (isFirst)
                    {
                        isFirst = false;
                        continue;
                    }
                    var method = frame.GetMethod();
                    if (method == null)
                        continue;
                    string className = method.DeclaringType.FullName;
                    string file = frame.GetFileName() ?? "Unknown File";
                    int line = frame.GetFileLineNumber();
                    int column = frame.GetFileColumnNumber();
                    stackString +=
                        $" - {className}.{method.Name} in [color=#6aacf3][u][url={file}]{file}[/url][/u][/color] at line:[color=#6aacf3]{line}[/color], column:[color=#ffa502]{column}[/color] \n";
                }
            }
            LogStackTrace = stackString;
        }
        LogType = logStruct.LogType.ToString();
        LogContent = logStruct.LogContent;
        LogCommand = logStruct.LogCommand;
    }

    public Dictionary Dictionarify()
    {
        Dictionary dic = new()
        {
            { "LogContent", LogContent },
            { "LogTime", LogTime },
            { "LogStackTrace", LogStackTrace },
            { "LogType", LogType },
            { "LogCommand", LogCommand },
        };
        return dic;
    }

    public static LogJson ParseDictionary(Dictionary dic)
    {
        return new LogJson()
        {
            LogContent = (string)dic["LogContent"],
            LogTime = (string)dic["LogTime"],
            LogStackTrace = (string)dic["LogStackTrace"],
            LogType = (string)dic["LogType"],
            LogCommand = (string)dic["LogCommand"],
        };
    }

    public string Stringify()
    {
        return Json.Stringify(Dictionarify());
    }

    public static LogJson ParseString(string jsonContent)
    {
        var result = Json.ParseString(jsonContent);
        var dic = result.AsGodotDictionary();
        LogJson logJson = new();
        logJson.LogContent = (string)dic["LogContent"];
        logJson.LogTime = (string)dic["LogTime"];
        logJson.LogType = (string)dic["LogType"];
        logJson.LogStackTrace = (string)dic["LogStackTrace"];
        logJson.LogCommand = (string)dic["LogCommand"];
        return logJson;
    }
}

// [Tool]
// [Serializable]
// public class LogJsonGroup
// {
//     public LogJson[] Logs;
//
//     public void Add(LogJson logJson)
//     {
//         if (Logs == null)
//         {
//             Logs = new[] { logJson };
//         }
//         else
//         {
//             var list = Logs.ToList();
//             list.Add(logJson);
//             Logs = list.ToArray();
//         }
//     }
//
//     public string Stringify()
//     {
//         if (Logs == null)
//             return "";
//         var array = new Array();
//         foreach (var item in Logs)
//         {
//             // array.Add(item.ToDictionary());
//         }
//         var str = Json.Stringify(array);
//         Dictionary dic = new Dictionary() { { "Logs", array } };
//         return Json.Stringify(dic);
//     }
//
//     public static LogJsonGroup ParseString(string jsonString)
//     {
//         var result = Json.ParseString(jsonString);
//         var logsDic = result.AsGodotDictionary();
//         if (!logsDic.ContainsKey("Logs"))
//             return null;
//         var array = logsDic["Logs"].AsGodotArray();
//         LogJsonGroup group = new();
//         foreach (var item in array)
//         {
//             var dic = item.AsGodotDictionary();
//             var logJson = ToLogJsonIns(dic);
//             group.Add(logJson);
//         }
//
//         return group;
//     }
//
//     public static LogJson ToLogJsonIns(Dictionary dic)
//     {
//         var logJson = new LogJson();
//         logJson.LogContent = (string)dic["LogContent"];
//         logJson.LogTime = (string)dic["LogTime"];
//         logJson.LogStackTrace = (string)dic["LogStackTrace"];
//         logJson.LogType = (string)dic["LogType"];
//         logJson.LogCommand = (string)dic["LogCommand"];
//
//         return logJson;
//     }
// }
