using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapesLibrary
{
    public abstract class ShapeFactory
    {
        public abstract Shape3D CreateShape();
    }
}

