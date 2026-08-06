using System;

namespace Thruster.IoC.Exceptions;
/*
 * Represents an exception that is thrown when an invalid reference is encountered.
 * 代表在遇到无效引用时抛出的异常
 */
public class InvalidReferenceException : Exception
{
    public InvalidReferenceException(string message) : base(message) { }
}
