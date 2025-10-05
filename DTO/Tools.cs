using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundamentos.Arrays.DTO
{
    static class Tools
    {
        private static readonly Random _rng = new Random();

        public static string GenerateLicensePlate()
        {
            // Ex.: ABC-1234
            string letters = new string(Enumerable.Range(0, 3)
                                     .Select(_ => (char)('A' + _rng.Next(0, 26))).ToArray());
            string numbers = _rng.Next(0, 9999).ToString("0000");
            return $"{letters}-{numbers}";
        }
    }

}
