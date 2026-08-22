using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

using Thruster.IoC.Data;
using Thruster.IoC.Exceptions;
using Thruster.Toolkit;

namespace Thruster.IoC.Attributes;

/*
 * IoC container based on attribute annotations.
 * 基于特性的IoC容器配置类
 */
public class AttributiveConfiguration : AbstractAttributiveConfiguration
{
    public AttributiveConfiguration(string divisonId, ObjectPool? pool = null) : base(false, pool)
    {
        this.ResolveDivison(divisonId);
        this.LazyInitialize();
    }
}

/*
 * Generic configuration class of IoC container based on attribute annotations.
 * 基于特性的IoC容器泛型配置类
 * 
 * receive a configuration class for automatic configuring.
 * 要求传入一个配置类
 */
public class AttributiveConfiguration<T> : AbstractAttributiveConfiguration where T : class
{
    private readonly T _config;
    public AttributiveConfiguration(string? divisonId = null, ObjectPool? pool = null) : base(false, pool)
    {
        var config_class = typeof(T);

        // 创建唯一的配置类空实例
        this._config = (T) (Activator.CreateInstance(config_class) 
            ?? throw new InvalidConfigurationException($"Cannot create empty instance of type<{config_class}>."));
        
        // 不指定divisonId时会扫描配置类标注信息上的[Divison(divisonId)]特性
        var divison_id = divisonId is null ? 
            (config_class.GetCustomAttribute<DivisonAttribute>(false) 
            ?? throw new InvalidConfigurationException($"Cannot resolve divison from class<{config_class.FullName}>.")).DivisonId
            : divisonId;

        this.ResolveDivison(divison_id);

        // 解析标注了[Data]的字段/方法/属性
        config_class.GetMembers()
            .Where(member => member.GetCustomAttribute<DataAttribute>(false) is not null)
            .ToList().ForEach(member =>
            {
                var data_attr = member.GetCustomAttribute<DataAttribute>(false)!;
                var id = string.IsNullOrEmpty(data_attr.Identifier) ? 
                StringPreprocessor.PascalToSnakeCase(member.Name) : data_attr.Identifier;
                this._pool.Dict.Add(id, GetMemberValue(member, this._config));
            });

        this.LazyInitialize();
    }

    /*
     * 通过成员信息自动解析类型并进行值的获取
     */
    private static object? GetMemberValue(MemberInfo member, object emptyInstance) => member switch
    {
        FieldInfo field => field.GetValue(emptyInstance),
        MethodBase method => method.Invoke(emptyInstance, []),
        PropertyInfo property => property.GetValue(emptyInstance),
        _ => throw new InvalidConfigurationException($"[Data] can only be annotated on fields/properties/methods!")
    };
}
