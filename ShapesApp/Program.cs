using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShapesLibrary;

namespace ShapesApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ShapeFactory sphereFactory = new SphereFactory(3.0);
            ShapeFactory cubeFactory = new CubeFactory(2.0);
            ShapeFactory cylinderFactory = new CylinderFactory(2.0, 5.0);

            Shape3D sphere = sphereFactory.CreateShape();
            Shape3D cube = cubeFactory.CreateShape();
            Shape3D cylinder = cylinderFactory.CreateShape();

            Console.WriteLine("=== Shapes Created Using Factory Method ===");

            sphere.Draw();
            Console.WriteLine($"Sphere volume: {sphere.CalculateVolume():F2}");

            cube.Draw();
            Console.WriteLine($"Cube volume: {cube.CalculateVolume():F2}");

            cylinder.Draw();
            Console.WriteLine($"Cylinder volume: {cylinder.CalculateVolume():F2}");

            Console.ReadLine();
        }
    }
}

