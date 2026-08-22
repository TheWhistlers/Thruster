using System;
using System.Collections.Generic;
using System.Text;
using Tomlyn.Model;

namespace Thruster.IoC.Data;

using _curr = (ObjectPool Pool, AbstractConfiguration? Configuration);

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
    public Dictionary<string, object?> Dict { get; protected set; } = new Dictionary<string, object?>();
    public static _curr Current { get; internal set; } = (GLOBAL_OBJECT_POOL, null);

    public bool ContainsKey(string key)
    {
        return Dict.ContainsKey(key);
    }

    public T TryGetObject<T>(string key)
    {
        if (Dict.TryGetValue(key, out var value))
        {
            if (value == null)
                throw new ArgumentNullException($"Value for key {key} is null");

            return (T)value;
        }

        throw new KeyNotFoundException($"Key not found: {key}");
    }
}

