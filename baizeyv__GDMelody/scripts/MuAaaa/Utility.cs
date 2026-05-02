using System.Collections.Generic;
using Godot;

namespace MuAaaa.Core;

public static class Utility
{
    public static List<T> FindNodesOfType<T>(Node parent)
        where T : Node
    {
        var result = new List<T>();
        foreach (var child in parent.GetChildren())
        {
            if (child is T typedChild)
            {
                result.Add(typedChild);
            }
            result.AddRange(FindNodesOfType<T>(child));
        }

        return result;
    }

    public static T FindNodeOfType<T>(Node parent)
    {
        foreach (var child in parent.GetChildren())
        {
            if (child is T typedChild)
            {
                return typedChild;
            }
        }

        return default;
    }

    public static T FindOrAddNode<T>(string path, string scriptPath, bool dontDestroy)
        where T : Node
    {
        if (string.IsNullOrEmpty(path))
            return null;

        var subPath = path.Split('/');
        if (subPath.Length == 0)
            return null;
        var root = Global.Tree.CurrentScene;
        return FindOrAddNode<T>(root, subPath, scriptPath, 0, dontDestroy);
    }

    public static T FindOrAddNode<T>(
        Node root,
        string[] subPath,
        string scriptPath,
        int index,
        bool dontDestroy
    )
        where T : Node
    {
        T client = null;

        var child = root.FindChild(subPath[index]);
        if (child != null)
        {
            client = (T)child.GetScript();
        }

        if (client == null)
        {
            var newNode = new Node();
            newNode.Name = subPath[index];

            if (index + 1 == subPath.Length)
            {
                var script = GD.Load($"res://{scriptPath}");
                newNode.SetScript(script);
            }

            client = (T)newNode.GetScript();

            if (dontDestroy && index == 0)
            {
                Global.Tree.Root.CallDeferred("add_child", client);
                // Global.Tree.Root.AddChild(client);
            }
            else
            {
                root.CallDeferred("add_child", client);
                // root.AddChild(client);
            }
        }

        return ++index == subPath.Length
            ? client
            : FindOrAddNode<T>(client, subPath, scriptPath, index, dontDestroy);
    }
}
