using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundamentos.Arrays.DTO
{
    class Truck : Vehicle
    {
        public double Weight { get; }

        public Truck(double speed, double weight) : base(speed)
        {
            Weight = weight;
            Wheels = weight < 400 ? 8 : 12;
        }

        public void Load(double extraWeight)
        {
            Console.WriteLine($"Loading {extraWeight} kg...");
        }
    }
}
