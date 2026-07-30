using Tomlyn.Model;
using Tomlyn;

using Thruster.IoC.Data;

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

    protected string _config = string.Empty;
    protected Data.ObjectPool? _pool;

    public ResourceConfiguration(string path, bool lazy = true, Data.ObjectPool? pool = null)
    {
        this.Lazy = lazy;
        /*
         * The path which starts with '#' indicates that it is in the resource directory under the current directory.
         * Otherwise, it indicates that it is an absolute path.
         * 以'#'开头的路径表示它位于当前目录下的资源目录中，否则则表示它是一个绝对路径
         */
        if (path.Trim().StartsWith('#'))
        {
            this.Path = System.IO.Path.Combine(
                Environment.CurrentDirectory,
                "resources",
                path.Trim()[1..]);
        }
        else
        {
            this.Path = path.Trim();
        }

        // Read the configuration file and store it in the _config variable
        // 读取配置文件，并将其存储在_config变量中
        using var reader = new StreamReader(this.Path);
        _config = reader.ReadToEnd();

        if (pool == null)
            this._pool = ObjectPool.GLOBAL_OBJECT_POOL;
        else
            this._pool = pool;

        /*
         * If it is not in lazy loading mode, then parse the configuration file and create all objects during initialization
         * 如果不是懒加载模式，则在初始化时就解析配置文件并创建所有对象
         */
        if (!Lazy)
        {
            var model = TomlSerializer.Deserialize<TomlTable>(_config)!;
            model.TryGetValue("config", out var configTable);

            foreach (var key in ((TomlTable)configTable).Keys)
                this.GetObject<object>(key);
        }
    }
    
    /*
     * Get the object of the specified type from the configuration file. (only in the table 'config')
     * 从配置文件中获取指定类型的对象（仅config表下）
     */
    public T GetObject<T>(string key) where T : class
    {
        ObjectPool.Current = this._pool!;

        /*
         * Return the object from the object pool if it already exists in the pool.
         * 如果对象池中已经存在该对象，则直接从对象池中获取并返回
         */
        if (this._pool!.ContainsByKey(key))
            return this._pool!.TryGetObject<T>(key);

        /*
         * Parse the configuration file, get the object of the specified key, and create the object based on type and value
         * 解析配置文件，获取指定key的对象，并根据type和value创建对象
         */
        var model = TomlSerializer.Deserialize<TomlTable>(_config)!;
        model.TryGetValue("config", out var configTable);
         ((TomlTable)configTable).TryGetValue(key, out var target);
        var t = (TomlTable)target;
        t.TryGetValue("type", out var targetType);

        /*
         * Parse the syntax of the reference variable pool. If the value does not exist, check whether the object references an object in the variable pool; otherwise, throw an error.
         * 解析引用变量池的语法，如果value不存在，则检查该对象是否引用了变量池中的对象，否则报错
         */

        // Check if the object has both a value and a reference, if so, throw an error
        // 如果同时存在value和ref，则报错
        if (t.ContainsKey("value") && t.ContainsKey("ref"))
            throw new InvalidDataException($"Object <{key}> has both a value and a reference, please considering removing one.");

        if (!t.TryGetValue("value", out var targetValue))
        {
            if (t.TryGetValue("ref", out var targetRef))
            {
                /*
                 * If the object pool does not exist, check if the object exists elsewhere in the configuration file (lazy loading enabled or order error).
                 * 如果对象池中不存在，则检查配置文件中其他地方是否存在该对象（启用了懒加载或顺序错误）
                 */
                if (!this._pool!.ContainsByKey(targetRef.ToString()!.Trim()))
                {
                    var res = this.GetObject<T>(targetRef.ToString()!.Trim());
                    this._pool!.Pool.Add(key, res);
                    return res;
                }
                else
                {
                    var res = this._pool!.TryGetObject<T>(targetRef.ToString()!.Trim());
                    this._pool!.Pool.Add(key, res);
                    return res;
                }
            }
            else
                throw new InvalidDataException($"Object <{key}> is neither a value nor a reference of other object.");
        }

        /* 
         * If it is a built-in type, then directly use TypeMapper to get its type and convert it, otherwise reflection is needed to create the object
         * 如果是内置类型，则直接使用TypeMapper获取其类型并进行转换，否则需要进行反射创建对象
         */
        if (TypeMapper.IsBuiltInType(targetType.ToString()!))
        {
            var res = (T)Convert.ChangeType(targetValue, TypeMapper.GetBuiltInType(targetType.ToString()!));
            this._pool!.Pool.Add(key, res);
            return res;
        }

        /*
         * Organize the object value into a dictionary format for passing into ObjectFactory.Create method.
         * 整理对象值为字典形式，方便传入ObjectFactory.Create<T>方法
         */
        var target_val = ((TomlTable)targetValue);
        var keys = target_val.Keys.ToArray();
        var values = target_val.Values.ToArray();
        var values_dict = new Dictionary<string, object>();

        for (int i = 0; i < target_val.Count; i++)
        {
            values_dict.Add(keys[i], values[i]);
        }

        var result = ObjectFactory.CreateInContext<T>(targetType.ToString()!, values_dict, (TomlTable)configTable);

        /*
         * Add the created object to the object pool, cache it to improve performance
         * 将创建的对象添加到对象池中，缓存以提高性能
         */
        this._pool!.Pool.Add(key, result);
        return result;
    }
}