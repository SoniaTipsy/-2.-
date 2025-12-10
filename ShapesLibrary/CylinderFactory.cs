using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesLibrary
{
    public class CylinderFactory : ShapeFactory
    {
        private readonly double _radius;
        private readonly double _height;

        public CylinderFactory(double radius = 1.0, double height = 2.0)
        {
            _radius = radius;
            _height = height;
        }

        public override Shape3D CreateShape()
        {
            return new Cylinder(_radius, _height);
        }
    }
}

