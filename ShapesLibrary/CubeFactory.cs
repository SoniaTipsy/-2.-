using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesLibrary
{
    public class CubeFactory : ShapeFactory
    {
        private readonly double _side;

        public CubeFactory(double side = 1.0)
        {
            _side = side;
        }

        public override Shape3D CreateShape()
        {
            return new Cube(_side);
        }
    }
}

