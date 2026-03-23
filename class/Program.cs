using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace @class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Guitar guitar = new Guitar();
            guitar.DoSomething();
            guitar.Play();
            Piano piano = new Piano();
            piano.Play();
        }
        interface IPlayable 
        {
            void Play();
        }
        class Guitar : IPlayable
        {
            public void Play()
            {
                Console.WriteLine($"трунь-трунь");
            }
            public void DoSomething()
            {
                Console.WriteLine($"Делает еще что-то");
            }
        }
        class Piano : IPlayable
        {
            public void Play()
            {
                Console.WriteLine($"до-ре-ми");
            }
        }
    }
}
