using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesLibrary
{
    public class Sphere : Shape3D
    {
        public double Radius { get; }

        public Sphere(double radius = 1.0)
        {
            Radius = radius;
        }

        public override double CalculateVolume()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(Radius, 3);
        }

        public override void Draw()
        {
            Console.WriteLine("Drawing a Sphere.");
        }
    }
}
