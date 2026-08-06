![hero](./assets/hero.png)

# Thruster

[![GitHub license](https://img.shields.io/badge/license-MIT-blue.svg)](https://raw.githubusercontent.com/dotnetcore/CAP/master/LICENSE.txt)

Thruster is a framework for desktop application developers aiming to optimize the experience of building an application.

Thruster provides IoC container, mircotask & event loop system, and etc. to help developers build an application quickly and easily.

## Features

To optimize development workflows of applications, it Provides a set of tools and libraries to optimize the
complexity of application development.

## Quick Start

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
