using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Attributes;

/*
 * Strategies when configuring IoC container by attributive way.
 * 特性配置IoC的装配属性的策略
 */
public enum ConfigurationStrategy
{
    BY_TYPE,
    BY_NAME
}
