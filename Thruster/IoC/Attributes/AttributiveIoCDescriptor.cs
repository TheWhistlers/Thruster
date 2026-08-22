using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

using Thruster.IoC.Attributes;
using Thruster.IoC.Data;
using Thruster.IoC.Exceptions;
using Thruster.Toolkit;

namespace Thruster.IoC.Attributes;

/*
 * Tuple of configured property containing property itself and configuring information.
 * 已配置属性的元组，包括属性本身以及配置信息
 */
using ConfiguredProperty = (string TargetIdentifier, string PropertyId);

/*
 * IoC descriptor based on attribute marking.
 * 基于特性标注的IoC描述器
 * -------------------------------------------
 * [Component(id)]
 * class <class-name>
 * {
 *      [Configure(id)]
 *      public <type> <name> { get; set; }
 * }
 */
public class AttributiveIoCDescriptor(string identifier, Type type)
{
    /*
     * 该组件类被创建后缓存时所使用的名称
     */
    public string Identifier { get; set; } = identifier;

    /*
     * Targaet type of automatically configured IoC container object.
     * IoC容器装配的目标类型
     */
    public Type TargetType { get; set; } = type;

    /*
     * Properties configured in IoC container.
     * IoC容器的配置项属性
     */
    public List<ConfiguredProperty> ConfiguredProperties { get; protected set; } = [];

    /*
     * Preparse configured property, recieving an empty instance.
     * 将配置属性预解析为Set方法调用集群，接受一个空实例对象
     */
    public MethodInvocation[] Preparse(ref object emptyInstance)
    {
        var result = new MethodInvocation[ConfiguredProperties.Count];

        for (int i = 0; i < ConfiguredProperties.Count; i++)
        {
            var (TargetIdentifier, PropertyId) = ConfiguredProperties[i];
            var curr_pool = ObjectPool.Current.Pool!;

            // 获取属性及其Setter
            var property = this.TargetType.GetProperty(PropertyId) ?? 
                throw new InvalidConfigurationException($"Property<{PropertyId}> not fount in type<{this.TargetType}>.");
            var setter = property.GetSetMethod() ?? 
                throw new InvalidConfigurationException($"Setter of property<{this.TargetType.GetProperty(PropertyId)?.Name}> doesn't exist or isn't accessible.");

            var invoc = new MethodInvocation(emptyInstance, setter);

            // 如果配置属性的配置对象存在，则在当前对象池中查询
            object? value;
            if (curr_pool.ContainsKey(TargetIdentifier))
            {
                value = curr_pool.Dict[TargetIdentifier];
            }
            else
            {
                // 否则则新创建一个新的空实例，并缓存至当前对象池中
                value = Activator.CreateInstance(property.PropertyType);
                ObjectPool.Current.Pool.Dict.Add(TargetIdentifier, value);
            }

            // 注入装配类型
            invoc.Arguments.Add("value", value);
            result[i] = invoc;
        }

        return result;
    }
}
