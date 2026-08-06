using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Tomlyn.Model;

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
        Type type;
        /*
         * If it is a built-in type, get the corresponding Type object from the dictionary; otherwise, look for the corresponding type in the current assembly.
         * 如果不是内置类型，则在当前程序集的类型中查找对应的类型
         */
        if (IsBuiltInType(typeName))
        {
            type = GetBuiltInType(typeName);
        }
        else
        {
            var assembly = Assembly.GetEntryAssembly();
            type = assembly?.GetType(typeName) ?? throw new ArgumentException($"Type '{typeName}' not found.");
        }

        return type;
    }

    public static bool IsArrayOrList(Type type) => type.IsArray || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>));

    public static Type ParseFromExpr(object expr)
    {
        if (expr is TomlTable t_expr)
        {
            return GetTypeByName(t_expr["type"].ToString()!);
        }
        else if (expr is TomlArray) return typeof(Array);
        else return IsBuiltInType(expr.GetType()) ? expr.GetType() : throw new InvalidDataException("Invalid expr!");
    }
}
