using System.Drawing;
using System.Numerics;

using Paterns._3D.Abstractions;

namespace Paterns._3D.Models;

public class Cube : Sharp<Cube>
{
    private Vector3 _vectors;
    public Vector3 Vectors
    {
        get => _vectors;
        set => _vectors = value;
    }
    public Cube(Vector3 position, Vector3 rotation, Vector3 scale, Color color, Vector3 vector3) : base(position, rotation, scale, color)
    {
        _vectors = vector3;
    }
    public override string ToString()
    {
        return $"Векторы: {Vectors}, Положение: {Position}, Поворот: {Rotation}, Растяжение:  {Scale}, Цвет: {Color}";
    }
}