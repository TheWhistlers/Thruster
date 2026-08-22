using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.IoC.Exceptions;

/*
 * Representing exceptions in operation of MethodInvocation.
 * 用于表示MethodInvocation相关操作的异常
 */
public class InvalidInvocationException(string message) : Exception(message) { }
