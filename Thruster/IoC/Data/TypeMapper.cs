using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Data;

/*
 * A mapper for converting type names to their corresponding Type objects.
 * 用于将类型名称转换为其对应Type对象的映射器
 */
public static class TypeMapper
{
    private static readonly Dictionary<string, Type> _typeMap = new Dictionary<string, Type>
    {
        { "string", typeof(string) },
        { "int", typeof(int) },
        { "float", typeof(float) },
        { "double", typeof(double) },
        { "bool", typeof(bool) },
        { "decimal", typeof(decimal) },
        { "long", typeof(long) },
        { "short", typeof(short) },
        { "byte", typeof(byte) },
        { "char", typeof(char) },
        { "object", typeof(object) },
        { "DateTime", typeof(DateTime) }
    };

    /*
     * Checks if the given type name is a built-in type.
     * 检查给定的类型名称是否为内置类型
     */
    public static bool IsBuiltInType(string typeName)
    {
        return _typeMap.ContainsKey(typeName);
    }

    public static Type GetBuiltInType(string typeName)
    {
        if (_typeMap.TryGetValue(typeName, out var type))
            return type;

        throw new ArgumentException($"Type '{typeName}' is not a built-in type.");
    }

    /*
     * Checks if the given type name is a built-in type.
     * 检查给定的类型是否为内置类型
     */
    public static bool IsBuiltInType(Type type)
    {
        return _typeMap.ContainsValue(type);
    }

    /*
     * Gets the Type object corresponding to the given type name.
     * 获取与给定类型名称对应的Type对象
     */
    public static Type GetTypeByName(string typeName)
    {
        return _typeMap.TryGetValue(typeName, out var type) ? type : throw new Exception($"Type '{typeName}' not found.");
    }
}
