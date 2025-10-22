using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Counter_MV.Models
{
    internal class Counter
    {
        public string Name { get; set; }
        public int Value { get; set; }
        public string Color { get; set; }
        public int StartValue { get; set; }

        public Counter(string name, int value, string color, int startValue)
        {
            Name = name;
            Value = value;
            Color = color;
            StartValue = startValue;
        }
    }
}
