using System;
using System.Collections.Generic;
using System.Text;

namespace Thruster.Toolkit;

    /*
     * A collection of utility methods for working with collections.
     * 用于处理集合的实用方法集合
     */
    public static class Collections
    {
        /*
         * Prints all items in the given collection. (By lines)
         * 打印集合中的所有项目（按行）
         */
        public static void PrintAll<T>(IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                Console.WriteLine(item);
            }
        }
        
    }
}
