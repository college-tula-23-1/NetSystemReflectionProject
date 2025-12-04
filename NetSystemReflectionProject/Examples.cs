using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace NetSystemReflectionProject
{
    public static class Examples
    {
        public static void GetTypeExample()
        {
            Unit infantry = new("Infantry");

            // typeof
            Type unitType = typeof(Unit);

            // Object.GetType()
            Type unitTypeTwo = infantry.GetType();

            // Type.GetType()
            Type unitTypeThree = Type.GetType("Unit", false, false);
        }

        public static void TypeInfoExample()
        {
            Type unitType = typeof(Unit);

            Console.WriteLine($"Name: {unitType.Name}");
            Console.WriteLine($"Full Name: {unitType.FullName}");
            Console.WriteLine($"Namespace: {unitType.Namespace}");
            Console.WriteLine($"Is struct: {unitType.IsValueType}");
            Console.WriteLine($"Is class: {unitType.IsClass}");
            Console.WriteLine();
            Console.WriteLine("Unit's interfaces:");
            foreach (var i in unitType.GetInterfaces())
                Console.WriteLine(i.Name);
            Console.WriteLine();
        }

        public static void GetMembersExample()
        {
            Type unitType = typeof(Unit);

            Console.WriteLine("All members of type:");
            foreach (MemberInfo member in unitType.GetMembers(
                BindingFlags.DeclaredOnly | BindingFlags.Instance
                | BindingFlags.NonPublic | BindingFlags.Public))
            {
                Console.WriteLine($"\t {member.DeclaringType} {member.MemberType} {member.Name}");
            }

            var memberSingle = unitType.GetMember("Attack");
        }

        public static void GetMethodsExample()
        {
            Type unitType = typeof(Unit);

            foreach (MethodInfo method in unitType.GetMethods(
                BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public))
            {
                string modificator = "";
                if (method.IsVirtual)
                    modificator += "virtual ";
                if (method.IsStatic)
                    modificator += "static ";
                Console.Write($"{modificator} {method.ReturnType.Name} {method.Name}(");

                ParameterInfo[] parameters = method.GetParameters();
                for (int i = 0; i < parameters.Length; i++)
                {
                    var param = parameters[i];

                    string pmodif = "";
                    if (param.IsIn) pmodif += "in ";
                    if (param.IsOut) pmodif += "out ";

                    Console.Write($"{param.ParameterType.Name} {pmodif} {param.Name}");

                    if (param.HasDefaultValue) Console.Write($" = {param.DefaultValue}");

                    if (i < parameters.Length - 1) Console.Write(", ");
                }
                Console.WriteLine(")");
            }
        }

        public static void GetMethodInvokeExample()
        {
            Type unitType = typeof(Unit);

            var attackMethod = unitType.GetMethod("Attack");

            attackMethod?.Invoke(new Unit(""), null);

            var printMethod = unitType.GetMethod("Print");
            printMethod?.Invoke(new Unit(""), new object[] { "Hello world" });

            MethodInfo? sumMethod = unitType.GetMethod("Sum");
            var result = sumMethod?.Invoke(new Unit(""), new object[] { 20, 30 });

            Console.WriteLine(result);
        }
    }

    
}
