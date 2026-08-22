# 命名空间 "Thruster.IoC.Data"

[![lang_zh_cn](https://img.shields.io/badge/Lang-简体中文-red)](./)   [![lang_en_us](https://img.shields.io/badge/Lang-English_(US)-blue)](./README.md)

## 介绍

	定义了IoC/DI逻辑的数据结构和数据处理类。

## Api文档

### IoCDescriptor

    一个标准的IoC容器对象描述器，应当包括如下的描述信息：**目标类型**、**存储值种类**、**存储值** 。

    在TOML配置文件约定中，所有表示配置值的项都称为 **expr**，**expr**中又分为如下子项：

1. **LITERAL**：字面量（包括数组），通常不标注类型直接写值，但必要的时候也可以显式的标注值，例如：*config.str = { type = "string", value = "Hello world!" }* 。

2. **CONSTRUCTOR**：构造函数调用，必须显式指明类型和参数字典，而参数字典中的参数键名必须严格一致，以防同类型不同含义参数的混淆。需要注意的是，参数的值也是 **expr** 。

3. **REFERENCE**：引用其他配置项对象，需要注意的是，对于引用类型，默认按引用传递；同时，即使配置项顺序颠倒或启用了延迟加载，仍然可以正确地引用到配置项，并且顺序会被倒置（先加载被引用项）。

### IoCDescriptorParser

    将TOML表/数组转换为符合IoC容器对象描述器的解析器。

##### 方法：

- **ParseFromTable**：从TOML表去构建一个IoC容器对象描述器。

- **ParseFromTomlArray**：从TOML数组对象构建一个强类型数组对象（单一类型）。

- **ParseExpr**：从 **expr** 构建一个IoC对象描述器。


### MethodInvocation

    方法调用操作的封装类，用于预加载反射式的方法调用，包括了**调用者**、**参数字典**、**方法信息**；该类封装了方法调用帧，并在方法调用执行前进行预处理，例如参数字典排序、自定义方法代理等操作。

    同时提供了**InvokeAll(methodInvocations)**方法用于批量地调用方法集群，并返回一个按序执行的返回值数组。

