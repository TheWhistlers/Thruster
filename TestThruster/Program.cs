using System.IO;

using Thruster.IoC;
using Thruster.IoC.Data;

namespace TestThruster;

internal class Person(string name, int age)
{
    public string Name { get; } = name;
    public int Age { get; } = age;
    public override string ToString()
    {
        return $"Person(Name: {Name}, Age: {Age})";
    }
}

internal class Dog(string name, string breed, Person owner)
{
    public string Name { get; set; } = name;
    public string Breed { get; set; } = breed;
    public Person Owner { get; set; } = owner;

    public override string ToString()
    {
        return $"Dog(Name: {Name}, Breed: {Breed}, Owner: {Owner})";
    }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
        var config = new ResourceConfiguration("#config.toml", false);
        foreach (var (k,v) in ObjectPool.GLOBAL_OBJECT_POOL.Pool)
            Console.WriteLine($"{k}: {v}");
    }
}
