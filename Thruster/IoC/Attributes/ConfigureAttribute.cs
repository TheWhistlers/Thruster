using System;
using System.Collections.Generic;
using System.Text;
using Thruster.Toolkit;

namespace Thruster.IoC.Attributes;

/*
 * Hint on properties, indicating that this property will be configured by IoC container.
 * 标注在属性上，用来表明该属性会被IoC容器自动装配
 */
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class ConfigureAttribute : Attribute
{
    public ConfigurationStrategy Strategy { get; protected set; }
    public string TargetIdentifier { get; internal set; }

    // 使用该构造函数的时候表明是按名称装配
    public ConfigureAttribute(string targetIdentifier)
    {
        this.Strategy = ConfigurationStrategy.BY_NAME;
        this.TargetIdentifier = targetIdentifier;
    }

    // 默认使用构造函数时按类型装配
    public ConfigureAttribute()
    {
        this.Strategy = ConfigurationStrategy.BY_TYPE;
        this.TargetIdentifier = string.Empty;
    }
}
