using System.Drawing;
using System.Numerics;

using Paterns._3D.Abstractions;
using Paterns._3D.Models;

namespace Paterns._3D.Demo;

public class RunTreeD
{
    public void Run()
    {
        Console.WriteLine("=== Prototype: 3D-объекты ===");

        Sphere originalSphere = new Sphere(
            new Vector3(1, 0, 0),
            new Vector3(0, 1, 0),
            new Vector3(1, 1, 1),
            Color.Red,
            67f
        );

        Sphere firstClone = originalSphere.Clone();
        firstClone.Position = new Vector3(0, 0, 0);
        firstClone.Color = Color.White;
        firstClone.Radius = 25f;

        Sphere secondClone = firstClone.Clone();
        secondClone.Position = new Vector3(0, 3, 0);
        secondClone.Color = Color.Black;
        secondClone.Radius = 10f;

        Cube originalCube = new Cube(
            new Vector3(-2, 0, 0),
            Vector3.Zero,
            Vector3.One,
            Color.Blue,
            new Vector3(2, 2, 2)
        );

        Cube cubeClone = originalCube.Clone();
        cubeClone.Position = new Vector3(-6, 0, 0);
        cubeClone.Color = Color.Yellow;
        cubeClone.Vectors = new Vector3(4, 4, 4);

        List<ISharp> shapes = new List<ISharp>
        {
            originalSphere,
            firstClone,
            secondClone,
            originalCube,
            cubeClone
        };

        foreach (ISharp shape in shapes)
        {
            Console.WriteLine(shape.ToString());
        }

        Console.WriteLine($"Оригинальный Sphere не изменился: {originalSphere}");
        Console.WriteLine($"Оригинальный Cube не изменился: {originalCube}");
        Console.WriteLine();
    }
}
