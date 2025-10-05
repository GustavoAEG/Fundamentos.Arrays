using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundamentos.Arrays.DTO
{
    class Sedan : Vehicle
    {
        public Sedan(double speed) : base(speed)
        {
            Wheels = 4;
        }
    }
}
