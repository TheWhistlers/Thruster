# Namespace "Thruster.IoC":

[![lang_zh_cn](https://img.shields.io/badge/Lang-简体中文-red)](./README.zh_cn.md)    [![lang_en_us](https://img.shields.io/badge/Lang-English_(US)-blue)](./)

## Introduction

  A library that implements IoC/DI functionality, including automatic configuration based on TOML files and attribute annotations.

## API Documentation

### AbstractConfiguration

  An abstract base class for all IoC container configuration classes, which standardizes the basic functions of IoC container configuration classes: lazy loading, object configuring, and object pool manipulation.

### AttributiveConfiguration

  An IoC container configuration class based on attribute annotations, which requires a partition name to be passed in when used.

  *⚠ It is worth noting that AttributiveConfiguration does not support lazy loading by default, because component classes that are not needed should not exist.*

- Partitions are determined by the **[Divide(namespaceId, divisionId)]** attribute annotation. Wildcards can be used when partitioning, for example, "Thruster.*" can include all sub-namespaces under the Thruster namespace into the same partition.
- Component classes are annotated with **[Component(Name)]**, where the Name property is optional and is used to specify the name during automatic assembly. The default value is the camelCase version of the class name.
- Component classes will be taken over by the IoC container under the specified partition and automatically assembled. When automatically assembling properties, you need to explicitly annotate them with **[Configure(Name)]**. Similarly, the Name property is optional and is used to specify the object to be automatically assembled.

### AttributiveConfiguration\<T\>

  An IoC container configuration class based on attribute annotations, which requires a partition name and a generic parameter of the configuration class to be passed in when used.

  The following configurations can be made in the configuration class:

- By annotating fields or properties in the configuration class with the **[Configure(Name)]** attribute, they can be injected into the IoC container. Even if these members are not marked as static, the configuration class object will not be instantiated repeatedly during automatic assembly. Instead, it will be singletons managed by the IoC container during configuration initialization.
- By annotating the returner methods (methods with return values) in the configuration class with the **[Data(Name)]** attribute, the return values can be automatically assembled after certain logical operations. It is worth noting that the returned values will be cached and will not be called repeatedly. This means that even if you instantiate the return value every time, when using the method annotated with **[Data(Name)]**, the return value is still a singleton.

### ResourceConfiguration

  An IoC container configuration class based on TOML files, which requires the configuration file path to be passed in when used. (The built-in shorthand "#" represents the resource folder under the execution directory)

  A standard Thruster TOML configuration file has the following conventions:

- It contains two tables **[app]** and **[config]**. The former configures basic application information, while the latter is used to configure the configuration items that need to be read.
- A standard configuration item can be in the following three forms:
  1. Literal: *For example: config.str = "Hello world!"*
  2. TOML table: *For example: config.person = { type = "Person", value = { name = "David", age = 18 } }* This represents calling the corresponding constructor to initialize the configuration item. The value part passes in the parameter dictionary of the constructor, and the names must be consistent, which is used to prevent parameter passing errors of the same type but with different meanings. You can also use the ref part to reference other configuration items. *For example: config.another_person = { type = "Person", ref = "person" }*
  3. Arrays of the same type: Although arrays of different types are allowed in the TOML specification, this is not standard in the C# domain.
