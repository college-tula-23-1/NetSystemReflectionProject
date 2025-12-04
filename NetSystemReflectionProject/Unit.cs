using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetSystemReflectionProject
{
    interface IAttackerable
    {
        void Attack();
    }

    interface IDefenderable
    {
        void Defender();
    }


    /// <summary>
    /// 
    /// </summary>
    public class Unit : IAttackerable, IDefenderable
    {
        int id;
        static int globalId = 0;

        int attackLevel;
        int defendLevel;

        public Unit(string name) : this(name, 0, 0) {}
        public Unit(string name, int attackLevel, int defendLevel) 
        { 
            this.id = ++globalId;

            this.Name = name;
            this.attackLevel = attackLevel;
            this.defendLevel = defendLevel;
        }
        public string Name { get; set; }
        public int Id { get; }

        public int AttackLevel
        {
            get => this.attackLevel;
            set => this.attackLevel = value;
        }

        public int DefendLevel
        {
            get => this.defendLevel;
            set => this.defendLevel = value;
        }

        public void Attack()
        {
            Console.WriteLine($"Unit {Name} attacked with {attackLevel} power level!");
        }

        public void Defender()
        {
            Console.WriteLine($"Unit {Name} defendered with {defendLevel} power level!!");
        }

        public void Method(in int value_in, out int value_out, int value_def = 50)
        {
            value_out = 100;
        }

        public void Print(string text)
        {
            Console.WriteLine($"Text: {text}");
        }

        public int Sum(int a, int b) => a + b;

        public override string ToString()
        {
            return $"Unit {Name}: id: {id}, attack: {attackLevel}, defend: {defendLevel}";
        }
    }
}
