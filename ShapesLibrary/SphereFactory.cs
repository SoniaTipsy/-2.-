using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesLibrary
{
    public class SphereFactory : ShapeFactory
    {
        private readonly double _radius;

        public SphereFactory(double radius = 1.0)
        {
            _radius = radius;
        }

        public override Shape3D CreateShape()
        {
            return new Sphere(_radius);
        }
    }
}

