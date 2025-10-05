using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundamentos.Arrays.DTO
{
    class Vehicle
    {
        public string LicensePlate { get; private set; }
        public double Speed { get; private set; }
        public int Wheels { get; protected set; }

        public Vehicle(double speed)
        {
            Speed = speed;
            LicensePlate = Tools.GenerateLicensePlate();
        }

        public double SpeedUp() {
            return Speed += 5; 
        }
        public double SlowDown()
        {
            return Speed -= 5;
        }
        public void Honk() => Console.WriteLine("HONK!");
    }
}
