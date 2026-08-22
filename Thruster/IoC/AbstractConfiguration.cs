using System;
using System.Collections.Generic;
using System.Text;

using Thruster.IoC.Data;

namespace Thruster.IoC;

public abstract class AbstractConfiguration
{
    protected ObjectPool _pool;

    /*
     * Enable lazy loading mode by default, the configuration file will only be parsed and objects will only be created when the GetObject method is called.
     * 默认启用懒加载模式，只有在调用GetObject方法时才会解析配置文件并创建对象
     */
    public bool Lazy { get; protected set; }

    public AbstractConfiguration(bool lazy = true, ObjectPool? pool = null)
    {
        // Assign Global Object Pool automatically when not appointed.
        // 不指定对象池时则自动分配全局对象池
        if (pool == null)
            this._pool = ObjectPool.GLOBAL_OBJECT_POOL;
        else
            this._pool = pool;

        this.Lazy = lazy;
    }

    /*
     * Restriction of initializing on whether lazy loading mode is enabled.
     * 规范是/否懒加载下的初始化逻辑
     */
    protected abstract void LazyInitialize();

    /*
     * Generic implementation of configuring/getting objects by IoC.
     * IoC容器装配/获取对象的泛型实现
     */
    public abstract T GetObject<T>(string key) where T : notnull;
}
