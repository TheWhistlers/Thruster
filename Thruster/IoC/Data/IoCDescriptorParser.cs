using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

using Thruster.IoC.Attributes;
using Thruster.IoC.Exceptions;
using Thruster.Toolkit;

using Tomlyn.Model;

namespace Thruster.IoC.Data;

/*
 * A parser for converting TOML tables into the IoC container object standard.
 * 将TOML表/数组转换为符合IoC容器对象描述器的解析器
 */
public static class IoCDescriptorParser
{
    /*
     * 从Toml表去构建一个IoC容器对象
     */
    public static IoCDescriptor ParseFromTable(TomlTable table)
    {
        var type = TypeMapper.GetTypeByName(
            StringPreprocessor.PreprocessIdentifier(table["type"].ToString()!)
            );

        // 解析type-value的IoC容器对象
        if (table.TryGetValue("value", out var value))
        {
            // 如果是一个TomlTable，说明是CONSTRUCTON表达式调用构造器构建IoC容器对象
            if (value is TomlTable tv) // tv = tabled_value
                return new IoCDescriptor(ValueCategory.CONSTRUCTOR, type, tv);
            else
                return new IoCDescriptor(ValueCategory.LITERAL, type, value);
        }

        // 解析type-ref的IoC容器对象
        if (table.TryGetValue("ref", out var reference))
        {
            return new IoCDescriptor(ValueCategory.REFERENCE, type,
                StringPreprocessor.PreprocessIdentifier(reference.ToString()!));
        }

        throw new InvalidOperationException($"Cannot parse the table to a IoC container object.");
    }

    /*
     * Construct a array object from TomlArrayType
     * 从Toml数组对象构建一个强类型数组对象
     */
    public static IoCDescriptor ParseFromTomlArray(TomlArray array)
    {
        var arr = array.ToArray();
        var types = new Type[arr.Length];

        for (int i = 0; i < arr.Length; i++)
            types[i] = TypeMapper.ParseFromExpr(arr[i]!);

        if (!Collections.AllEqual(types))
            throw new InvalidDataException($"Cannot resolve array containing different types.");

        var target_type = types.First();
        var result = Array.CreateInstance(target_type, arr.Length);

        for (int i = 0; i < arr.Length; i++)
            result.SetValue(ObjectFactory.Create(ParseExpr(arr[i]!)), i);

        return new IoCDescriptor(ValueCategory.LITERAL, result.GetType(), result);
    }

    /*
     * Parse IoC container descriptor object from expr.
     * 从expr解析出IoC容器描述器
     */
    public static IoCDescriptor ParseExpr(object expr) => expr switch
    {
        TomlTable t_expr => ParseFromTable(t_expr),
        TomlArray t_a_expr => ParseFromTomlArray(t_a_expr),
        _ => new IoCDescriptor(ValueCategory.LITERAL, expr.GetType(), expr)
        
    };

    /*
     * Create attributive IoC container descriptor from component type.
     * 从组件类的类信息创建特性标注的IoC容器对象描述器
     */
    public static AttributiveIoCDescriptor ParseFromType(string identifier, Type type)
    {
        var properties = type.GetProperties();

        var res = new AttributiveIoCDescriptor(identifier, type);

        foreach (var property in properties)
        {
            var config_attr = property.GetCustomAttribute<ConfigureAttribute>(false);

            if (config_attr is not null)
            {
                // 确定配置属性的配置目标的名称
                var config_target_identifier = config_attr.Strategy switch
                {
                    ConfigurationStrategy.BY_TYPE => StringPreprocessor.PascalToSnakeCase(property.PropertyType.Name),
                    ConfigurationStrategy.BY_NAME => config_attr.TargetIdentifier,
                    _ => throw new InvalidConfigurationException($"Unexpected configuring strategy<{config_attr.Strategy}>.")
                };

                res.ConfiguredProperties.Add((config_target_identifier, property.Name));
            }
        }

        return res;
    }
}
