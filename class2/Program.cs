using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace class2
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        interface IAnimal
        {
            void Voice();
        }
        class Cat : IAnimal
        {
            public string name;
            public string gender;
            public int age;
            public int weight;
            public bool breed;
            public void Voice()
            {
                Console.WriteLine($"мяу-мяу");
            }
            public void Countlives()
            {
                Console.WriteLine($"Введите какую жизнь проживает ваш код");
                int lives = Convert.ToInt32(Console.ReadLine());
                if (lives >= 1 && lives <= 8)
                {
                    Console.WriteLine($"Ваш(а) кот(кошка) еще может прожить {9 - lives}");
                }
                else if (lives == 9)
                {
                    Console.WriteLine($"Сожалею, но эта последняя жихнь");
                }
                else
                {
                    Console.WriteLine($"Невверный ввод");
                }
            }
            public void EatWaterNorm(string gender, int age, int weight, bool breed)
            {
                if (gender.ToLower() == "male")
                {
                    if (breed)
                    {

                    }
                    else
                    {

                    }
                }
                else if (gender.ToLower() == "female")
                {
                    if (breed)
                    {

                    }
                    else
                    {

                    }
                }
            }
        }
        class Dog : IAnimal
        {
            public void Voice()
            {
                Console.WriteLine($"гаф-гаф");
            }
        }
        class Parrot : IAnimal
        {
            public void Voice()
            {
                Console.WriteLine($"попка дурак");
            }
        }
    }
}
