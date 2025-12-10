using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesLibrary
{
    public class Cube : Shape3D
    {
        public double Side { get; }

        public Cube(double side = 1.0)
        {
            Side = side;
        }

        public override double CalculateVolume()
        {
            return Math.Pow(Side, 3);
        }

        public override void Draw()
        {
            Console.WriteLine("Drawing a Cube.");
        }
    }
}

