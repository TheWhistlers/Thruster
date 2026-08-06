using Tomlyn.Model;
using Tomlyn;

using Thruster.IoC.Data;
using Thruster.Toolkit;
using System.IO;

namespace Thruster.IoC;

/*
 * IoC container based on TOML configuration files
 * 基于TOML配置文件的IoC容器
 */
public class ResourceConfiguration
{
    /*
     * Path of the resource file. 
     * 配置文件的路径
     */
    public string Path { get; protected set; }
    /*
     * Enable lazy loading mode by default, the configuration file will only be parsed and objects will only be created when the GetObject method is called.
     * 默认启用懒加载模式，只有在调用GetObject方法时才会解析配置文件并创建对象
     */
    public bool Lazy { get; protected set; }

    protected TomlTable _config;
    protected ObjectPool _pool;

    public ResourceConfiguration(string path, bool lazy = true, ObjectPool? pool = null)
    {
        this.Lazy = lazy;
        this.Path = StringPreprocessor.PreprocessPath(path);

        // Cache the contents under the config table to avoid re-parsing the configuration file every time GetObject() is called.        
        // 缓存config表下的内容，避免每次调用GetObject都要重新解析配置文件
        using var reader = new StreamReader(this.Path);
        var config_text = reader.ReadToEnd();

        var model = TomlSerializer.Deserialize<TomlTable>(config_text)!;
        if (model.TryGetValue("config", out var configTable))
            this._config = configTable as TomlTable ?? throw new InvalidDataException("The 'config' table is not a valid TOML table.");
        else
            throw new InvalidDataException("The configuration file does not contain a 'config' table.");

        // Assign Global Object Pool automatically when not appointed.
        // 不指定对象池时则自动分配全局对象池
        if (pool == null)
            this._pool = ObjectPool.GLOBAL_OBJECT_POOL;
        else
            this._pool = pool;

        // If it is not in lazy loading mode, then parse the configuration file and create all objects during initialization
        // 如果不是懒加载模式，则在初始化时就解析配置文件并创建所有对象
        if (!Lazy)
            foreach (var key in _config.Keys)
                this.GetObject<object>(key);
    }

    /*
     * Get the object of the specified type from the configuration file. (only in the table 'config')
     * 从配置文件中获取指定类型的对象（仅config表下）
     */
    public T GetObject<T>(string key) where T : notnull
    {
        // Set the global object pool and context being manipulated to the current object pool and the current configuration context.
        // 设定全局正在操控的的对象池和上下文为当前的对象池和配置上下文
        ObjectPool.Current = (this._pool, _config);
        var identifier = StringPreprocessor.PreprocessIdentifier(key);

        // Return the object from the object pool if it already exists in the pool.
        // 如果对象池中已经存在该对象，则直接从对象池中获取并返回
        if (this._pool.ContainsKey(identifier))
            return this._pool.TryGetObject<T>(identifier);

        // 构建IoC容器对象的描述器
        IoCDescriptor? ioc_target = null;
        if (this._config.TryGetValue(identifier, out var value))
        {
            if (value is TomlTable tv)
            {
                ioc_target = IoCDescriptorParser.ParseFromTable(tv);
            }
            else
            {
                ioc_target = new IoCDescriptor(ValueCategory.LITERAL, value.GetType(), value);
            }
        }

        if (ioc_target == null) 
            throw new InvalidDataException($"Invalid loading value for <{identifier}>");

        var res = (T)ObjectFactory.Create(ioc_target);
        this._pool.Dict.Add(identifier, res);

        return res;
    }
}