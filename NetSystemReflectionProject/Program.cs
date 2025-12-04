using NetSystemReflectionProject;
using System.Reflection;

Type unitType = typeof(Unit);

foreach(ConstructorInfo ctor in unitType.GetConstructors())
{
    Console.Write($"{unitType.Name}(");
    ParameterInfo[] parameters = ctor.GetParameters();
    for(int i = 0; i < parameters.Length; i++)
    {
        var param = parameters[i];
        Console.Write($"{param.ParameterType.Name} {param.Name}");
        if(i < parameters.Length - 1) Console.Write(", ");
    }
    Console.WriteLine(")");
}

var ctorUnit = unitType.GetConstructor(new[] {typeof(string), typeof(int), typeof(int) });

var unit = (Unit?)ctorUnit?.Invoke(new object[] { "Archer", 10, 15 });
unit?.Attack();