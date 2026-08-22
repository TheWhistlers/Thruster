using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false)]
public class DataAttribute(string? identifier = null) : Attribute
{
    public string Identifier { get; set; } = identifier is null ? string.Empty : identifier;
}
