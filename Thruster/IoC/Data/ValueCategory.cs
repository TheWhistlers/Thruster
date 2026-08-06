using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Data;

/*
 * 描述IoC容器对象的赋值类别
 * LITERAL: 字面量赋值（针对内置类型）
 * CONSTRUCTOR: 构造器调用（针对）
 * REFERENCE: 引用其他IoC对象
 */
public enum ValueCategory
{
    LITERAL,
    CONSTRUCTOR,
    REFERENCE
}
