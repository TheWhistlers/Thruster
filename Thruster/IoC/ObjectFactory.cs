using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Thruster.IoC.Data;
using Tomlyn.Model;

namespace Thruster.IoC;

/*
 * A factory for creating objects based on type and value information.
 * 基于类型和值信息创建对象的工厂
 */
public static class ObjectFactory
{
    public static T CreateInContext<T>(string targetType, Dictionary<string, object> targetValue, TomlTable ctx) where T : class
    {
        var typeName = targetType.ToString()!.Trim();
        Type? type = null;

        // When recursively creating objects in the parameter list, if it is a built-in type, it is directly converted to the corresponding value type, otherwise the corresponding type is obtained through reflection.
        // 递归创建参数列表中的对象时，如果是内置类型，则直接转换为对应的值类型，否则通过反射获取对应的类型
        if (TypeMapper.IsBuiltInType(typeName))
        {
            type = TypeMapper.GetTypeByName(typeName);
            return (T)Convert.ChangeType(targetValue.Values.First(), type);
        }
        else
        {
            var assembly = Assembly.GetEntryAssembly();
            type = assembly?.GetType(typeName);
        }

        if (type == null)
            throw new InvalidDataException($"Type {typeName} not found.");

        /*
         * Parse targetValue as the constructor parameters of the corresponding type.
         * 解析targetValue为type对应类型的构造器参数
         */
        var ctors = type?.GetConstructors();
        if (ctors == null || ctors.Length == 0)
            throw new Exception($"Type {typeName} has no public constructors.");

        var is_ctor_matched = false;

        ConstructorInfo? target_ctor = null;

        // Check if there is a matching constructor.
        // 判断是否有匹配的构造函数
        foreach (var ctor in ctors)
        {
            var parameters = ctor.GetParameters();

            if (parameters.Length == targetValue.Count && parameters.All(p => targetValue.ContainsKey(p.Name!)))
            {
                target_ctor = ctor;
                is_ctor_matched = true;
                break;
            }
        }

        if (!is_ctor_matched)
            throw new Exception($"Type {typeName} has no matching constructor for the provided parameters.");

        // Parse the values of the constructor parameters.
        // 解析构造函数参数的值
        var value_args = targetValue.Values.ToArray();
        var args = new object[value_args.Length];

        for (int i = 0; i < value_args.Length; i++)
        {
            // Convert the parameter value from the configuration file to the corresponding type based on the parameter type and name.
            // 根据需求的参数类型及名称来转换配置文件中的同名参数值
            var paramType = target_ctor?.GetParameters()[i].ParameterType;
            var paramName = target_ctor?.GetParameters()[i].Name;

            targetValue.TryGetValue(paramName!, out var param_value);

            if (paramType == null)
                throw new Exception($"Parameter <{paramName}> not found.");

            if (param_value == null)
                throw new Exception($"Value of parameter <{paramName}> is null.");

            if (TypeMapper.IsBuiltInType(paramType))
            {
                if (param_value is TomlTable t_pv)
                {
                    if (t_pv.ContainsKey("value"))
                        args[i] = Convert.ChangeType(t_pv["value"], paramType);
                    else if (t_pv.ContainsKey("ref"))
                        args[i] = ObjectPool.Current.TryGetObject<T>(t_pv["ref"].ToString()!)!;
                    else
                        throw new InvalidDataException($"Parameter <{paramName}> is neither a value nor a reference of other object.");
                }
                else
                {
                    // If the built-in type is not a TomlTable object, check if it is a simplified parameter passing
                    // 如果内置类型不是一个Toml表对象，检查是否为简化传参
                    args[i] = Convert.ChangeType(param_value, paramType);
                }
            }
            else
            {
                /*
                 * Create a reference type object recursively
                 * 递归调用创建引用类型的对象
                 */
                var t_pv = (TomlTable)param_value;
                // Check if the object has both a value and a reference, if so, throw an error
                // 如果同时存在value和ref，则报错
                if (t_pv.TryGetValue("value", out _) && t_pv.TryGetValue("ref", out _))
                    throw new InvalidDataException($"Parameter <{paramName}> has both a value and a reference, please considering removing one.");

                if (!t_pv.TryGetValue("value", out var target_val))
                {
                    if (t_pv.TryGetValue("ref", out var targetRef))
                    {
                        /*
                         * If the current object pool does not have a reference object, check if the configuration file context has a reference object. If it exists, create the reference object first, and then create the current object.
                         * 如果当前对象池不存在引用对象，则检查配置文件上下文中是否存在引用对象，如果存在，则先创建引用对象，再创建当前对象
                         */
                        if (ObjectPool.Current.ContainsByKey(targetRef.ToString()!.Trim()))
                        {
                            args[i] = ObjectPool.Current.TryGetObject<T>(targetRef.ToString()!.Trim())!;
                            continue;
                        }
                        else if (ctx.ContainsKey(targetRef.ToString()!.Trim()))
                        {
                            /*
                             * Create an object based on the configuration file context, avoiding null reference issues caused by lazy loading and order errors.
                             * 依据配置文件上下文来创建对象，规避懒加载和顺序错误导致的空引用问题
                             */
                            var ref_val = (TomlTable)ctx[targetRef.ToString()!.Trim()];
                            var ref_type = ref_val["type"].ToString()!.Trim();
                            var ref_value = ((TomlTable)ref_val["value"]);

                            if (ref_value is TomlTable rv_t)
                                args[i] = CreateInContext<object>(ref_type, rv_t.ToDictionary(), ctx);
                            else
                                args[i] = Convert.ChangeType(ref_value, TypeMapper.GetTypeByName(ref_type));

                            ObjectPool.Current.Pool.Add(targetRef.ToString()!.Trim(), args[i]);
                            continue;
                        }
                        else
                            throw new InvalidDataException($"Reference <{targetRef}> not found.");
                    }
                    else
                        throw new InvalidDataException($"Object <{paramName}> is neither a value nor a reference of other object.");
                }

                var val = (TomlTable)target_val;
                var keys = val.Keys.ToArray();
                var values = val.Values.ToArray();
                var values_dict = new Dictionary<string, object>();

                for (int j = 0; j < val.Count; j++)
                    values_dict.Add(keys[j], values[j]);

                args[i] = CreateInContext<object>(paramType.FullName!, values_dict, ctx);
            }
        }

        // Create an object according to the matching constructor.
        // 根据符合要求的构造函数创建对象
        return (T)target_ctor!.Invoke(args);
    }
}
