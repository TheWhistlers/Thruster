using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Thruster.IoC.Data;
using Thruster.Toolkit;

namespace Thruster.IoC.Attributes;

public abstract class AbstractAttributiveConfiguration : AbstractConfiguration
{
    public Dictionary<string, AttributiveIoCDescriptor> DescriptorsMapper { get; set; } = [];

    protected AbstractAttributiveConfiguration(bool lazy = true, ObjectPool? pool = null) : base(lazy, pool) { }

    protected override void LazyInitialize()
    {
        this.DescriptorsMapper.Keys
                .ToList().ForEach(id => this.GetObject<object>(id));
    }

    protected void ResolveDivison(string divisonId)
    {
        var components = ComponentScanner.ComponentsDivisons[divisonId];

        // 构建特性描述器集群
        foreach (var (identifier, component) in components)
            this.DescriptorsMapper.Add(identifier, IoCDescriptorParser.ParseFromType(identifier, component));

    }

    public override T GetObject<T>(string? key = null)
    {
        // Set the global object pool and context being manipulated to the current object pool and the current configuration context.
        // 设定全局正在操控的的对象池和上下文为当前的对象池和配置上下文
        ObjectPool.Current = (this._pool, this);
        var identifier = key is not null ? 
            StringPreprocessor.PreprocessIdentifier(key) :
            StringPreprocessor.PascalToSnakeCase(typeof(T).Name);

        if (this._pool.ContainsKey(identifier))
            return this._pool.TryGetObject<T>(identifier);

        var res = (T)ObjectFactory.Create(this.DescriptorsMapper[identifier]);
        this._pool.Dict.Add(identifier, res);

        return res;
    }
}
