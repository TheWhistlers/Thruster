using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class DivisonAttribute(string divisonId) : Attribute
{
    public string DivisonId { get; set; } = divisonId;
}
