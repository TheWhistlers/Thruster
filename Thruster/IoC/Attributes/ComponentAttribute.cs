using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = true)]
public class ComponentAttribute(string? identifier = null) : Attribute
{
    public string Identifier { get; set; } = identifier is null ? string.Empty : identifier;
}
