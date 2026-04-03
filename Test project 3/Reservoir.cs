using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_project_3
{
    internal class Reservoir
    {
        private double volume;
        private string material;
        private double current;

        public Reservoir(double volume)
        {
            this.volume = volume;
            material = "Concrete";
            current = 0;
        }
        public Reservoir(double volume, string material)
        {
            this.volume = volume;
            this.material = material;
            current = 0;
        }
        public Reservoir(double volume, string material, double current)
        {
            this.volume = volume;
            this.material = material;
            this.current = current;
        }
        public void Fill(double amount)
        {
            if (current + amount <= volume)
            {
                current += amount;
                Console.WriteLine("Filled " + amount + " liters. Current volume: " + current);
            }
            else
            {
                Console.WriteLine("Cannot fill " + amount + " liters. Not enough capacity.");
            }
        }
        public void Empty(double amount)
        {
            if (current - amount >= 0)
            {
                current -= amount;
                Console.WriteLine("Emptied " + amount + " liters. Current volume: " + current);
            }
            else
            {
                Console.WriteLine("Cannot empty " + amount + " liters. Not enough water.");
            }
        }
        public void GetInfo()
        {
            Console.WriteLine("Volume: " + volume);
            Console.WriteLine("Material: " + material);
            Console.WriteLine("Current volume: " + current);
        }

    }
}
