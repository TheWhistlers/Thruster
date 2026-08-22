# 命名空间 "Thruster.Toolkit"

[![lang_zh_cn](https://img.shields.io/badge/Lang-简体中文-red)](./README.zh-cn.md)   [![lang_en_us](https://img.shields.io/badge/Lang-English_(US)-blue)](./)

## 介绍

	Thruster内置的工具类，用于简化开发流程并去除不必要的代码重复。

## Api文档

### Collections

    集合相关的工具类，包括了如下的工具方法：

- 扩展方法**PrintAll()**：用于快速打印集合中的每个元素，仅应在调试时使用，功能较为简陋。

- **EqualsIgnoringOrder(a, b)**：在忽略顺序的情况下匹配两个集合中的元素是否相同，一般用于无序集合的判等逻辑。

- 扩展方法**AllEquals()**：判断一个集合内的元素是否全部相同，一般用于判断object[]（TOML标准数组）向单一类型的前提转化。

- 扩展方法**For(operation)**：实现了LINQ形式的For循环，需要传入一个回调函数，接受当前元素和当前循环游标。

- 扩展方法**Extract(extractor)**：提取出某个类组成的数组的某一属性/字段并组成新的数组。

### Pipeline\<T\>

    实现了管道运算逻辑的辅助工具类，用于解耦复杂的函数调用链。

    #示例：处理复杂的字符串数据
    
```c#
var str = Pipeline.Create("     Hello world  ")
            .Map(s => s.Trim())
            .Map(s => s.ToUpper())
            .Tap(s => Console.WriteLine(s))
            .Result;
```

- **Map(mapper)**：用于对当前值进行值变换，变换后的值会被传入下一管道入口。

- **Tap(callback)**：用于对当前值进行无副作用的操作，值会被顺延至下一管道入口。

- **Result**：上一管道的末尾值，用于收束管道运算链。

### Pipeline

    管道运算类的工具类，包括了创建管道及操作管道的便捷方法。

- **Create\<T\>(initial)**：用于快捷创建管道起点。

### StringPreprocessor

    内置的字符串预处理工具，按一定的约定预处理用户输入的字符串。