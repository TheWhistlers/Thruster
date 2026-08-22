using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Thruster.Toolkit;

/*
* A collection of utility methods for working with collections.
* 用于处理集合的实用方法集合
*/
public static class Collections
{
    /*
    * Print all the elements in the collection by line.
    * 按行打印出集合中所有的元素
    */
    public static void PrintAll<T>(this IEnumerable<T> self)
    {
        foreach (var item in self)
            Console.WriteLine(item?.ToString());
    }

    /*
     * 在忽略顺序的情况下判断两个集合里的元素是否相同
     */
    public static bool EqualsIgnoringOrder<T>(IEnumerable<T> a, IEnumerable<T> b) where T : notnull
    {
        if (a == null && b == null)
            return true;


        if (a == null || b == null)
            return false;

        if (a.Count() != b.Count())
            return false;

        // 创建字典统计每个元素出现的次数
        var dict = new Dictionary<T, int>();

        // 统计第一个列表
        foreach (var item in a)
        {
            dict.TryGetValue(item, out int count);
            dict[item] = count + 1;
        }

        // 减去第二个列表的元素
        foreach (var item in b)
        {
            if (!dict.TryGetValue(item, out int count))
                return false; // 元素不存在

            if (count == 1)
                dict.Remove(item);
            else
                dict[item] = count - 1;
        }

        return dict.Count == 0;
    }

    /*
     * 判断一个集合内的元素是否全部相同
     */
    public static bool AllEqual<T>(IEnumerable<T> collection)
    {
        using var enumerator = collection.GetEnumerator();
        
        // 排除空集合的情况
        if (!enumerator.MoveNext()) 
            return true;

        var first = enumerator.Current;
        while (enumerator.MoveNext())
        {
            if (!Equals(enumerator.Current, first))
                return false;
        }

        return true;
    }

    /*
     * for loop in LINQ form for array.
     * LINQ形式的for循环
     */
    public static void For<T>(this T[] self, Action<T, int> operation)
    {
        for (int i = 0; i < self.Length; i++)
            operation(self[i], i);
    }

    /*
     * Extract properties/fields from an array of certain class.
     * 提取出某个类组成的数组的某一属性/字段并组成新的数组
     */
    public static R[] Extract<T, R>(this T[] self, Func<T, R> extractor) where T : notnull where R : notnull
    {
        var result = new R[self.Length];
        self.For((curr, i) => result[i] = extractor(curr));
        return result;
    } 
}
