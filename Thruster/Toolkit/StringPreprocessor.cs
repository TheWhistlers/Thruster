using System;
using System.Collections.Generic;
using System.IO;

namespace Thruster.Toolkit;

/*
 * Preprocessor of string
 * 预处理字符串的工具类
 */
public static class StringPreprocessor
{
    /*
     * 预处理路径字符串，如果以'#'开头，则表示它位于当前目录下的资源目录中，否则则表示它是一个绝对路径
     */
    public static string PreprocessPath(string path)
    {
        if (path.Trim().StartsWith('#'))
        {
            return Path.Combine(
                Environment.CurrentDirectory,
                "resources",
                path.Trim()[1..]);
        }
        else
        {
            return path.Trim();
        }
    }

    /*
     * Preprocess type name string, remove leading and trailing spaces, if it is empty, throw an exception
     * 预处理标识符字符串，去除前后空格，如果为空则抛出异常
     */
    public static string PreprocessIdentifier(string identifier)
    {
        if (string.IsNullOrEmpty(identifier))
            throw new ArgumentNullException("Identifier cannot be null or empty.");
        
        return identifier.Trim();
    }
}
