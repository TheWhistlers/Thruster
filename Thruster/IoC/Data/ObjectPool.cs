using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Data;

/*
 * Buffer for caching objects in the IoC container.
 * 缓存IoC容器的对象池
 */
public class ObjectPool(string identifier)
{
    /*
     * 全局对象池，不指定对象池的IoC容器会使用这个对象池
     */
    public static readonly ObjectPool GLOBAL_OBJECT_POOL = new ObjectPool("global");
    protected string Identifier { get; set; } = identifier;
    public Dictionary<string, object?> Pool { get; set; } = new Dictionary<string, object?>();
    public static ObjectPool Current { get; internal set; } = GLOBAL_OBJECT_POOL;

    public bool ContainsByKey(string key)
    {
        return Pool.ContainsKey(key);
    }

    public T TryGetObject<T>(string key)
    {
        if (Pool.TryGetValue(key, out var value))
        {
            if (value == null)
                throw new ArgumentNullException($"Value for key {key} is null");

            return (T)value;
        }

        throw new KeyNotFoundException($"Key not found: {key}");
    }
}

