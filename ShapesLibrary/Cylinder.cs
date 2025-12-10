using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesLibrary
{
    public class Cylinder : Shape3D
    {
        public double Radius { get; }
        public double Height { get; }

        public Cylinder(double radius = 1.0, double height = 2.0)
        {
            Radius = radius;
            Height = height;
        }

        public override double CalculateVolume()
        {
            return Math.PI * Math.Pow(Radius, 2) * Height;
        }

        public override void Draw()
        {
            Console.WriteLine("Drawing a Cylinder.");
        }
    }
}

