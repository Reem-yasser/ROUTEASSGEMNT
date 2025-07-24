using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01
{
    enum WeekDays { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

    enum Season { Spring, Summer, Autumn, Winter }

    [Flags]
    enum PERMISSIONS : Byte
    {
        Read = 1,
        Write = 2,
        Delete = 3,
        Execute = 4
    }

    enum Colors { Red, Green, Blue }

    internal struct PERSON
    {
        public int Age { get; set; }
        public string Name { get; set; }

        public PERSON (string _name, int _age)
        {
            Age = _age;
            Name = _name;

        }
    }
    internal struct POINT
    {
        public double X { get; set; }
        public double Y { get; set; }
        public POINT (double _X, double _Y)
        {
            X = _X;
            Y = _Y;
        }

    }

}
