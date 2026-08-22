using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class DivideAttribute(string namespaceId, string divisonId) : Attribute
{
    public string NamespaceId { get; set; } = namespaceId;
    public string DivisonId { get; set; } = divisonId;
}
