using System.Drawing;
using System.Numerics;

namespace Paterns._3D.Abstractions;

public class Sharp<T> : ISharp where T : Sharp<T>
{
    protected Vector3 _position;
    protected Vector3 _rotation;
    protected Vector3 _scale;
    protected Color _color;
    
    public Vector3 Position {get => _position; set => _position = value;}
    public Vector3 Rotation {get => _rotation; set => _rotation = value;}
    public Vector3 Scale {get => _scale; set => _scale = value;}
    public Color Color {get => _color;  set => _color = value;}

    public Sharp(Vector3 position, Vector3 rotation, Vector3 scale, Color color)
    {
        _position = position;
        _rotation = rotation;
        _scale = scale;
        _color = color;
    }
    
    public T Clone() => (T)MemberwiseClone();

    ISharp ISharp.Clone() => Clone();
    
    public override string ToString()
    {
        return $", Положение: {Position}, Поворот: {Rotation}, Растяжение:  {Scale}, Цвет: {Color}";
    }
}