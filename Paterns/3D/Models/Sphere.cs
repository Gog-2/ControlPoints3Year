using System.Drawing;
using System.Numerics;

using Paterns._3D.Abstractions;

namespace Paterns._3D.Models;

public class Sphere : Sharp<Sphere>
{
    private float _radius;
    public float Radius
    {
        get => _radius;
        set
        {
            _radius = value;
        }
    }
    
    public Sphere(Vector3 position, Vector3 rotation, Vector3 scale, Color color, float radius) : base(position, rotation, scale, color)
    {
        _radius = radius;
    }

    public override string ToString()
    {
        return $"Радиус: {Radius}, Положение: {Position}, Поворот: {Rotation}, Растяжение:  {Scale}, Цвет: {Color}";
    }
}