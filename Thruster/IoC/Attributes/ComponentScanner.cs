using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

using Thruster.Toolkit;

namespace Thruster.IoC.Attributes;

using ConfiguredType = (string Identifier, Type TypeInfo);

internal static class ComponentScanner
{
    /*
     * Types marked up with [Component] will be recorded.
     * 标注了[Component]的类型会被记录下来
     */
    public readonly static Dictionary<string, List<ConfiguredType>> ComponentsDivisons = [];

    /* 
     * According to the convention, you need to use attribute[Divide(namespaceId, divisonId)], to divide all the component classes into a divison.
     * 按照约定，使用特性[Divide(namespaceId, divisonId)]，将某一命名空间下的所有组件类都分区至某一区
     * what should be reminded is that the Wildcards is allowed.
     * 值得注意的是，通配符是被准许的
     */
    public readonly static Dictionary<string, string> DivisonsMapper = new()
    {
        { "Thruster.*", "thruster" }
    };

    /*
     * Load all the configurations of divisons.
     * 加载所有的分区配置
     */
    private static void LoadDivisons(Assembly[] assemblies)
    {
        // 扫描分区特性，规划分区规则
        foreach (var assembly in assemblies)
        {
            var dividingTypes = assembly.GetTypes()
                        .Where(type => type.GetCustomAttributes<DivideAttribute>(false).Any());
            foreach (var type in dividingTypes)
            {
                var dividings = type.GetCustomAttributes<DivideAttribute>(false)!;
                foreach (var dividing in dividings)
                {
                    DivisonsMapper.Add(dividing.NamespaceId, dividing.DivisonId);
                    ComponentsDivisons.Add(dividing.DivisonId, []);
                }
            }
        }
    }
    
    /*
     * Scanning all the classes in non-built-in assemblies, after loading this module.
     * 在当前的模块被加载后，扫描当前非内置程序集下的所有类
     */
    private static void ScanComponents(Assembly[] assemblies)
    {
        foreach (var assembly in assemblies)
        {
            var types = assembly!.GetTypes();

            foreach (var type in types)
            {
                // Scanning only classes with [Component] 
                // 仅扫描[Component]类
                var component = type.GetCustomAttribute<ComponentAttribute>(false);

                if (component == null)
                    continue;

                // Generate name of the configuration of components.
                // 指定组件默认装配时的名称/指定装配的名称
                var identifier = string.IsNullOrEmpty(component.Identifier) ? 
                    StringPreprocessor.PascalToSnakeCase(type.Name!) : component.Identifier;

                // Create list of components by divisons.
                // 分区地构建组件类列表
                var divisonId = DivisonsMapper[type.Namespace!];
                ComponentsDivisons[divisonId].Add((identifier, type));
            }
        }
    }

    [ModuleInitializer]
    internal static void Initialize()
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies().ToList();
        assemblies.RemoveAll(a => a.GetName()!.Name!.StartsWith("System."));

        LoadDivisons([.. assemblies]);
        ScanComponents([.. assemblies]);
    }
}
