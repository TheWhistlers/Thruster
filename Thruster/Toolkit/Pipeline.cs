using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.Toolkit;

/*
 * Helper class of more convenient chain-invocations and other operations.
 * 管道辅助类，用于方便的链式调用和进行辅助操作
 */
public class Pipeline<T>(T initial) where T : notnull
{
    public T Result { get; protected set; } = initial;

    /*
     * Operate mapping for current data.
     * 对当前数据进行映射操作
     */
    public Pipeline<T> Map(Func<T, T> mapper, string? stepName = null)
    {
        this.Result = mapper(this.Result);
        return this;
    }

    /*
     * Operate conditional logic for current data, receiving callbacks for different cases.
     * 对当前数据进行逻辑判断，接受两个回调函数，用于执行不同的逻辑
     */
    public Pipeline<T> IfElse(Func<T, bool> predicate, Action<T>? trueCallback = null, Action<T>? falseCallback = null)
    {
        if (predicate(this.Result))
            trueCallback?.Invoke(this.Result);
        else
            falseCallback?.Invoke(this.Result);
        return this;
    }

    public Pipeline<T> If(Func<T, bool> predicate, Action<T>? trueCallback = null)
    {
        if (predicate(this.Result))
            trueCallback?.Invoke(this.Result); 

        return this;
    }

    /*
     * Operate without any effects.
     * 无副作用地进行操作
     */
    public Pipeline<T> Tap(Action<T> operation)
    {
        operation(this.Result);
        return this;
    }

    /*
     * Convert to pipeline of other type.
     * 转换为其他类型的管道
     */
    public Pipeline<U> Convert<U>(Func<T, U> converter) where U : notnull
    {
        return Pipeline.From(converter(this.Result));
    }

}

/*
 * Factory and extension class for Pipeline<T>.
 * Pipeline<T>的工厂及扩展方法类
 */
public static class Pipeline
{
    public static Pipeline<T> From<T>(T initial) where T : notnull
    => new Pipeline<T>(initial);
}