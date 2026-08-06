using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC;

/*
 * IoC container based on Attributes
 * 基于特性的IoC容器
 */
public class AttributiveConfiguration
{
    public static void Run<T>() where T : notnull
    {
        var target = typeof(T);

        var attrs = target.GetType().GetCustomAttributes(true);


    }
}
