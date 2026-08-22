using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Linq;

using Thruster.IoC.Exceptions;
using Thruster.Toolkit;

namespace Thruster.IoC.Data;

/*
 * 封装方法调用过程的类
 */
public class MethodInvocation
{
    public object Caller { get; set; }
    public MethodBase Method { get; set; }
    public Dictionary<string, object?> Arguments { get; set; }

    public MethodInvocation(object caller, MethodBase method)
    {
        this.Caller = caller;
        this.Method = method;
        this.Arguments = [];
    }

    /*
     * Process parameters dictionary in disorder, and invoke the method with them.
     * 依据参数字典处理乱序参数，并填入参数列表，调用函数本身
     */
    public object? Invoke()
    {
        if (this.Caller.GetType() != this.Method.DeclaringType)
            throw new InvalidInvocationException($"Unexpected caller type<{this.Caller.GetType()}>, required<{this.Method.DeclaringType}>");

        object? result = null;
        object?[] parameters;

        // Optimization: skip ordering if the number of Arguments equals one.
        // 优化：如果参数只有一个则跳过排序直接传递即可
        if (this.Arguments.Count == 1)
            parameters = [this.Arguments.Values.FirstOrDefault()];
        else
            parameters = OrderParameters(this.Method, this.Arguments);

        if (GetReturnType(this.Method) != typeof(void))
            result = this.Method.Invoke(this.Caller, parameters);
        else
            this.Method.Invoke(this.Caller, parameters);

        return result;
    }

    /*
     * Order parameters in order accroding to the method requirements.
     * 构造顺序正确的参数列表
     */
    internal static object?[] OrderParameters(MethodBase method, Dictionary<string, object?> parameters_dict)
    {
        var parameters = method.GetParameters();

        if (parameters.Length != parameters_dict.Count)
            throw new InvalidInvocationException($"Unmatched number between method's parameters<{parameters.Length}> and given parameters<{parameters_dict.Count}>.");

        // 明确需求的参数顺序
        var req_types = parameters.Extract(parameter => parameter.ParameterType);
        var req_names = parameters.Extract(parameter => parameter.Name ?? string.Empty);

        // 名称匹配是必须的，防止同类型不同位置参数的混淆
        if (
            Collections.EqualsIgnoringOrder(parameters_dict.Keys, req_names) &&
            Collections.EqualsIgnoringOrder(parameters_dict.Values, req_types)
            )
            throw new InvalidInvocationException($"Unmatched parameters when invoking method<{method.Name}>.");

        var result = new object?[parameters.Length];

        for (int i = 0; i < result.Length; i++)
            result[i] = parameters_dict[parameters[i].Name!];

        return result;
    }

    /*
     * Get return type of the method.
     * 获取当前方法的返回值类型
     */
    internal static Type GetReturnType(MethodBase method)
    {
        ArgumentNullException.ThrowIfNull(method);

        if (method is MethodInfo mi)
            return mi.ReturnType;

        if (method is ConstructorInfo ci)
            return ci.DeclaringType!;

        throw new NotSupportedException($"Type<{method.GetType()}> not supported.");
    }

    /*
     * Invoke methods in bulk.
     * 批量地调用方法集群
     */
    public static object?[] InvokeAll(params MethodInvocation[] invocations)
    {
        var result = new object?[invocations.Length]; 
        invocations.For((curr, i) => result[i] = invocations[i].Invoke());
        return result;
    }
}
