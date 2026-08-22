using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

using Thruster.Toolkit;

using Tomlyn.Model;

namespace Thruster.IoC.Data;

/*
 * Descriptor of standard of IoC container object
 * IoC容器对象标准的描述器，用于描述IoC容器中对象的类型和值信息
 * ------------------------------------------------------
 * 依据Category决定Value的值类型：
 * LITERAL: TypeMapper内置类型（内置类型的字面量）
 * CONSTRUCTOR: TomlTable（调用构造器传入的参数列表及构造类型）
 * REFERENCE: string（引用对象的的标识符）
 */
public class IoCDescriptor(ValueCategory category, Type targetType, object? value)
{
    public ValueCategory Category { get; set; } = category;
    public Type TargetType { get; set; } = targetType;
    public object? Value { get; set; } = value;

    public bool IsLiteral { get => this.Category == ValueCategory.LITERAL; }
    public bool IsRef { get => this.Category == ValueCategory.REFERENCE; }
    public bool IsCtor { get => this.Category == ValueCategory.CONSTRUCTOR; }

    /*
     * From a REFERENCE value object get its identifier
     * 从一个引用赋值的对象中获取所引用的对象的名称
     */
    public string GetReferenceName()
    {
        if (!this.IsRef)
            throw new InvalidOperationException($"Cannot get a reference from a <{this.Category}> expression.");

        return StringPreprocessor.PreprocessIdentifier(Value?.ToString()!);
    }

    /*
     * Preparse CONSTRUCTOR expression, resolving them into constructor and dictionary of parameters
     * 预解析构造器调用的表达式，将其拆解为构造器对象和参数字典的形式
     */
    public (ConstructorInfo, Dictionary<string, object?>) PreparseConstructorExpression()
    {
        if (!this.IsCtor)
            throw new InvalidOperationException($"Cannot get constructor from a <{this.Category}> expression.");

        var ctor_expr = Value as TomlTable ?? throw new InvalidDataException($"Wrong value in a constructor invocation expression.");

        // 匹配合适的构造器
        var param_names = ctor_expr.Keys;
        var param_values = ctor_expr.Values;

        // 先根据输入的构造器参数列表匹配对应的构造器
        ConstructorInfo? matched_ctor = null;

        foreach (var ctor in this.TargetType.GetConstructors())
        {
            var parameters = ctor.GetParameters();
            var parameter_names = new string[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
                parameter_names[i] = parameters[i].Name!;

            // 匹配构造器的参数个数及名称，不匹配类型（***）
            if (parameters.Length == param_values.Count &&
                parameters.All(p => param_names.Contains(p.Name!)) &&
                Collections.EqualsIgnoringOrder(param_names, parameter_names)
                )
            {
                matched_ctor = ctor;
                break;
            }
        }

        if (matched_ctor == null)
            throw new InvalidOperationException($"Matching constructor of type <{this.TargetType}> failed.");

        // 构造顺序正确的参数列表
        var parameters_dict = new Dictionary<string, object?>();

        foreach (var parameter in matched_ctor.GetParameters())
        {
            var p_name = parameter.Name!;
            var p_type = parameter.ParameterType!;

            if (ctor_expr.TryGetValue(p_name, out var param_value))
            {
                if (param_value is TomlTable tpv)
                {
                    var param_ioc_info = IoCDescriptorParser.ParseFromTable(tpv);

                    if (param_ioc_info.TargetType != p_type)
                        throw new InvalidOperationException($"Wrong type assignment expected<{p_type}>, but received <{param_ioc_info.TargetType}>.");

                    parameters_dict.Add(p_name, ObjectFactory.Create(param_ioc_info));
                }
                else 
                    if (param_value is TomlArray apv)
                {
                    parameters_dict.Add(p_name, ObjectFactory.Create(IoCDescriptorParser.ParseFromTomlArray(apv)));
                }
                else
                {
                    parameters_dict.Add(p_name, Convert.ChangeType(param_value, p_type));
                }
            }
        }
        return (matched_ctor, parameters_dict);
    }

    /*
     * Return the value of LITERAL IoC container object
     * 将字面量类型的IoC容器对象存储的值转化后返回
     */
    public object ConvertLiteral()
    {
        if (!IsLiteral)
            throw new InvalidOperationException($"Cannot convert a non-LITERAL IoC container object.");

        // 如果储存的值类型为TomlArray，则解析后再返回
        if (this.Value is TomlArray t_arr)
            return ObjectFactory.Create(IoCDescriptorParser.ParseFromTomlArray(t_arr));
        else
            return Convert.ChangeType(this.Value, TargetType)!;
    }
}