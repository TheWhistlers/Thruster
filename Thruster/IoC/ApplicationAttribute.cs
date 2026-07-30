using System;
using System.Collections.Generic;
using System.Text;

/*
 * Implementation of the IoC container for managing dependencies.
 * 实现依赖管理的IoC容器
 */
namespace Thruster.IoC
{
    /*
     * Mark the main application class for the IoC container.
     * 标记IoC容器的主应用程序类
     */
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class ApplicationAttribute : Attribute
    {
        public string Name { get; protected set; }

        public ApplicationAttribute(string name)
        {
            this.Name = name;
        }
    }
}
