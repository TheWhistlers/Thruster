using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using Thruster.Toolkit;
using Tomlyn.Model;

namespace Thruster.IoC.Data;

/*
 * A parser for converting TOML tables into the IoC container object standard.
 * 将TOML表转换为符合IoC容器对象规范的解析器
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
     * 从expr解析出IoC容器对象描述器
     */
    public static IoCDescriptor ParseExpr(object expr)
    {
        if (expr is TomlTable t_expr)
            return ParseFromTable(t_expr);
        else if (expr is TomlArray ta_expr)
            return ParseFromTomlArray(ta_expr);
        else
            return new IoCDescriptor(ValueCategory.LITERAL, expr.GetType(), expr);
    }
}
