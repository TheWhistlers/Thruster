using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = true)]
public sealed class ComponentAttribute(string identifier) : Attribute
{
    public string Identifier { get; private set; } = identifier;
}
