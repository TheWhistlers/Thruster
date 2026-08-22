using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Thruster.IoC.Attributes;
using Thruster.IoC.Exceptions;

using Tomlyn.Model;

namespace Thruster.IoC.Data;

/*
 * A factory for creating objects.
 * 创建对象的工厂
 */
public static class ObjectFactory
{
    /*
     * Create objects based on "type-value" IoC descriptor.
     * 基于类型和值信息的IoC描述器创建对象
     */
    public static object Create(IoCDescriptor info)
    {
        switch (info.Category)
        {
            // 如果是字面量，说明是内置类型，直接取出值返回即可
            case ValueCategory.LITERAL: 
                return info.ConvertLiteral();
            // 如果是构造器构造，取出构造器信息和参数列表，直接调用即可
            case ValueCategory.CONSTRUCTOR:
                var (ctor, p_dict) = info.PreparseConstructorExpression();
                return ctor.Invoke([..p_dict.Values]);
            // 如果是引用类型，则取出引用对象的标识符，开始查找
            case ValueCategory.REFERENCE:
                object? result = null;

                var ref_target = info.GetReferenceName();
                var (pool, config) = ObjectPool.Current;
                var ctx = ((ResourceConfiguration)config!)._config;

                // 如果当前对象池中存在所引用对象则直接取出
                if (pool.ContainsKey(ref_target))
                {
                    result = pool.TryGetObject<object>(ref_target);
                }
                else if (ctx!.ContainsKey(ref_target))
                {
                    // 如果当前对象池内不存在，就去配置上下文中寻找，防止懒加载和错序引用
                    result = Create(IoCDescriptorParser.ParseFromTable((TomlTable)ctx[ref_target]));
                }

                if (result == null)
                    throw new InvalidReferenceException($"Reference <{ref_target}> not found, please check the spell or create it before referencing.");
                
                pool.Dict.Add(ref_target, result);
                return result;

            default: 
                throw new InvalidDataException($"Invalid IoC container object!");
        }
    }

    /*
     * Create objects based on attributive IoC descriptor.
     * 基于特性标注的IoC描述器创建对象
     */
    public static object Create(AttributiveIoCDescriptor info)
    {
        var emptyInstance = Activator.CreateInstance(info.TargetType) ?? 
            throw new InvalidConfigurationException($"Cannot create empty instance of type<{info.TargetType.Name}, please check whether the constructor without parameters existed.>");

        MethodInvocation.InvokeAll(info.Preparse(ref emptyInstance));

        return emptyInstance;
    }
}
