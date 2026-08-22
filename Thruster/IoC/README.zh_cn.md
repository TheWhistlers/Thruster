# 命名空间 "Thruster.IoC"

[![lang_zh_cn](https://img.shields.io/badge/Lang-简体中文-red)](./)   [![lang_en_us](https://img.shields.io/badge/Lang-English_(US)-blue)](./README.md)

## 介绍

    实现IoC/DI功能的库, 包含了基于TOML文件和特性标注的自动装配。

## Api文档

### AbstractConfiguration

    所有IoC容器配置类的抽象基类，规范了IoC容器配置类的基本功能：延迟加载，装配对象，对象池的操控。

### AttributiveConfiguration

    基于特性标注的IoC容器配置类，使用时需传入一个分区名称。

    *⚠ 值得注意的是，AttributiveConfiguration默认不支持延迟加载，因为不需要用到的组件类是不应当存在的。*

- 分区由 **[Divide(namespaceId, divisonId)]** 特性标注确定，分区时可以使用通配符，例如"Thruster.*"可以将Thruster命名空间下的所有子命名空间都归入同一分区。

- 组件类 **（Component class）** 被标注 **[Component(Name)]** ，其中Name属性可选，用于指定被自动装配时的名称，默认值为类名的小驼峰写法。

- 组件类会被指定分区下的IoC容器接管，并自动装配，自动装配属性时需要显式的标注 **[Configure(Name)]**，同样地，Name属性是可选的，用于在自动装配时指定自动装配的对象。

### AttributiveConfiguration\<T\>

    基于特性标注的IoC容器配置类，使用时需传入一个分区名称和一个配置类的泛型参数。

    在配置类中可以进行如下的配置：

- 通过 **[Configure(Name)]** 特性标注将配置类中的字段或属性注入到IoC容器中，即使这些成员没有被标注为静态，但在自动装配时也不会重复实例化配置类对象，而是在配置初始化时，由IoC容器接管进行单例化。

- 通过 **[Data(Name)]** 特性标注将配置类中的返回器方法（具有返回值的方法）中，用于在进行一定逻辑运算的后返回值的自动装配，值得注意的是，返回的值会被缓存，而不会反复调用，这使得即使您每次都在实例化返回值，但在使用 **[Data(Name)]** 标注的方法时，返回值仍是单例的。

### ResourceConfiguration

    基于TOML文件的IoC容器配置类，使用时需要传入配置文件路径。（内置简写"#"代表执行目录下的resource文件夹）

    标准的Thruster TOML配置文件具有如下约定：

- 包含两张表 **[app]** 和 **[config]**，前者配置应用程序基本信息等，后者用于配置需要被读取的配置项。
- 一个标准的配置项可以是如下三种形式：
    1. 字面量：*例如：config.str = "Hello world!"*

    2. TOML表：*例如：config.person = { type = "Person", value = { name = "David", age = 18 } }* 代表调用对应的构造器来初始化配置项，value部分传入构造器的参数字典，名称是必须一致的，这被用于防范同类型但不同含义的参数传递错误；也可以用ref部分来引用其他的配置项 *例如 config.another_person = { type = "Person", ref = "person" }*

    3. 同类型数组：尽管在TOML规范中不同类型的数组是被准许的，但这在C#领域中是不规范的。