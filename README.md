![hero](./assets/hero.png)

# Thruster

[![GitHub license](https://img.shields.io/badge/license-MIT-blue.svg)](https://raw.githubusercontent.com/dotnetcore/CAP/master/LICENSE.txt)

Thruster is a framework for desktop application developers aiming to optimize the experience of building an application.

Thruster provides IoC container, mircotask & event loop system, and etc. to help developers build an application quickly and easily.

## Features

To optimize development workflows of applications, it Provides a set of tools and libraries to optimize the
complexity of application development.

## Quick Start

### Configurations on TOML files.
1. Download Thruster from Nuget
2. In Main() function, we create an IoC container and load it (Attentions: lazy loading mode enabled by default)

```C#
using Thruster.IoC;

...

public static void Main(string[] args)
{
    var config = new ResourceConfiguration("#config.toml");
    var str = config.GetObject<string>("str");

    Console.WriteLine(str);
}
```

Configure something in the #config.toml ('#' refers to the 'resources' directory of your source directory)

Here's a hint, you have to markup the type of your configured object and assign a value or reference of other objects.

```TOML
[app]
name = "TestThruster"
version = "1.0.0"
author = [ "Whistler" ]

[config]
str = {
    type = "string",
    value = "Hello Thruster!"
}
```

Run it and you'll get a print of "Hello Thruster!"

* Class type are supported as well

```C#
internal class Person(string name, int age)
{
  public string Name { get; set; } = name;
  public int Age { get; set; } = age;
}
```

```TOML
[config]
person = {
	type = "YourNamespace.Person",
    value = {
    	name = "David",
        age = 18
    }
}
```

When you're initalizing an object of  a class, you can assign value through simply "name" = "value" form to invoke corresponding consturctor of the class.

But if you're willing to use the uniform syntax, that's supported.

```TOML
[config]
person = {
	type = "YourNamespace.Person",
    value = {
    	name = { type = "string", value = "David" },
        age = { type = "int", value = 18 }
    }
}
```

* Reference other object in the configurations.

```TOML
[config]
person1 = {
	type = "YourNamespace.Person",
    value = {
    	name = "David",
        age = 18
    }
}

person2 = {
	type = "YourNamespace.Person",
    ref = "person1"
}
```

using `ref` to reference other object in the config table, and it will load the ref target if in lazy laoding mode.

Complex reference is also considered.

```TOML
[config]
person = {
	type = "YourNamespace.Person",
    value = {
    	name = "David",
        age = 18
    }
}

dog = {
	type = "YourNamespace.Dog",
    value = {
    	name = "Buddy",
        breed = "Chinese Native Dog",
        owner = { type = "YourNamespace.Person", ref = "person" }
    }
}
```

In the above examples, even if you wirte these configurations disorderly, Thruster.IoC will find the correct referred object.

### Configurtions on attribute annotations.

1. Create divison with attribute **[Divide(namespaceId, divisonId)]**, which can be annotated on any class.

2. Create an instance of AttributiveConfiguration with divison id.

```c#
var config = new AttributiveConfiguration("my_divison");
```

3. In namespace you have divided, you need to explicitly declare which class should be managed by IoC container with attribute **[Component(identifier)]**, 
and it's worth noting that the identifier is *optional* , whose default value is the snake case of the component class. 

    And you need to declare explicitly which property should be configured automatically with attribute **[Configure(identifier)]**, and identifier is *optional* as well.

Example :

```c#
namespace MyNamespace;

public class DataAccessor
{
    public string Save(string id)
    {
        return $"user_{id}";
    }
}

[Component]
public class DataService
{
    [Configure]
    public DataAccessor Accessor { get; set; }

    public string Register(string id)
    {
        this.Accessor.Save(id);
    }
}

[Component]
public class DataController
{
    [Configure]
    public DataService Service { get; set; }

    public string HandleRequest(string id)
    {
        this.Service.Register(id);
    }
}
```

4. AttribuiveConfiguration *doesn't support lazy loading* , because of the convention that unused component classes shouldn't exist.
So, all the component classes will be loaded in the object pool.

    And then you can use the default name ( which is *optional* and can be inferred by generic parameters ) or the name you assigned to get the instance.

```c#
var controller = config.GetObject<DataController>();
Console.WriteLine(controller.HandleRequest("David"));
```

Run it and you will get the print of "user\<David\>".

### Generic attributive configurations

When you want to declare global configurations, the **AttibutiveConfiguration\<T\>** can be applied.

1. Declare configurations in forms of *Fields* / *Methods* / *Properties* with attribute **[Data(identifier)]** to make it automatically loaded in your divison.

```
[Divison("my_divison")]
public class AppConfig
{
    [Data]
    public string AppVersion = "0.0.0.0";

    [Data]
    public List<string> Authors { get; set; } = [ "ABC", "DEF" ];

    [Data("now")]
    public string GetFormattedDateNow() => $"{DateTime.Now:D}";
}
```

2. In examples above, you can use name *app_version* / *authors* / *now* to access, and values are singletons which is noteworthy.
```c#
[Data("new_person")]
public Person GetNewPerson() => new Person("Jack", 18L);

...

var b = ReferenceEquals(config.GetObject<Person>("new_person"), config.GetObject<Person>("new_person"));
Console.WriteLine(b);
```

In traditional method invocations, it will be false because it will return a new instance every time we invoke GetNewPerson()

But in this way, it will be true because the value has been buffered before we invoke GetObject\<Person\>("new_person").