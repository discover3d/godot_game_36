using System;

namespace MuAaaa.Core.SingletonKit;

public class NodePathAttribute : Attribute
{
    public NodePathAttribute(string nodeName)
    {
        NodeName = nodeName;
    }

    public string NodeName { get; private set; }
}
