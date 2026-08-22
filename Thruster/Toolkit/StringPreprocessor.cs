using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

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

    /*
     * Convert large camel class name in .NET standard into small camel key name in Thruster.
     * 将.NET标准中的大驼峰类名转化为蛇形的Thruster key形式
     */
    public static string PascalToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var result = new StringBuilder();

        for (int i = 0; i < input.Length; i++)
        {
            char current = input[i];

            if (char.IsUpper(current))
            {
                // 如果不是第一个字符，且前一个字符是小写或数字，则加下划线
                if (i > 0 && (char.IsLower(input[i - 1]) || char.IsDigit(input[i - 1])))
                {
                    result.Append('_');
                }
                // 如果当前是大写，后一个是小写，且前一个也是大写（如 XMLParser -> xml_parser）
                else if (i > 0 && i + 1 < input.Length &&
                         char.IsUpper(input[i - 1]) && char.IsLower(input[i + 1]))
                {
                    result.Append('_');
                }
            }

            result.Append(char.ToLowerInvariant(current));
        }

        return result.ToString();
    }
}
