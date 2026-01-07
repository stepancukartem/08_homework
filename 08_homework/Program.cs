namespace _08_homework 
{ 
class Rectangle
{
    public int A { get; set; }
    public int B { get; set; }

    public Rectangle()
    {
        A = 1;
        B = 1;
    }

    public Rectangle(int a, int b)
    {
        if (a < 0 || b < 0)
            throw new ArgumentException("Sides must be >= 0");

        A = a;
        B = b;
    }

    public override string ToString()
    {
        return $"Rectangle: A = {A}, B = {B}";
    }

    #region Equals & GetHashCode
    public override bool Equals(object? obj)
    {
        return obj is Rectangle r && A == r.A && B == r.B;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(A, B);
    }
    #endregion

    #region Unary operators (++ --)
    public static Rectangle operator ++(Rectangle r)
    {
        r.A++;
        r.B++;
        return r;
    }

    public static Rectangle operator --(Rectangle r)
    {
        if (r.A > 0) r.A--;
        if (r.B > 0) r.B--;
        return r;
    }
    #endregion

    #region Binary operators (+ - * /)
    public static Rectangle operator +(Rectangle r1, Rectangle r2)
    {
        return new Rectangle(r1.A + r2.A, r1.B + r2.B);
    }

    public static Rectangle operator -(Rectangle r1, Rectangle r2)
    {
        int a = r1.A - r2.A;
        int b = r1.B - r2.B;

        if (a < 0 || b < 0)
            throw new Exception("Side cannot be negative");

        return new Rectangle(a, b);
    }

    public static Rectangle operator *(Rectangle r1, Rectangle r2)
    {
        return new Rectangle(r1.A * r2.A, r1.B * r2.B);
    }

    public static Rectangle operator /(Rectangle r1, Rectangle r2)
    {
        if (r2.A == 0 || r2.B == 0)
            throw new DivideByZeroException();

        return new Rectangle(r1.A / r2.A, r1.B / r2.B);
    }
    #endregion

    #region Compare operators (== != < > <= >=)
    public static bool operator ==(Rectangle r1, Rectangle r2)
    {
        return r1.Equals(r2);
    }

    public static bool operator !=(Rectangle r1, Rectangle r2)
    {
        return !(r1 == r2);
    }

    public static bool operator >(Rectangle r1, Rectangle r2)
    {
        return (r1.A * r1.B) > (r2.A * r2.B);
    }

    public static bool operator <(Rectangle r1, Rectangle r2)
    {
        return (r1.A * r1.B) < (r2.A * r2.B);
    }

    public static bool operator >=(Rectangle r1, Rectangle r2)
    {
        return (r1.A * r1.B) >= (r2.A * r2.B);
    }

    public static bool operator <=(Rectangle r1, Rectangle r2)
    {
        return (r1.A * r1.B) <= (r2.A * r2.B);
    }
    #endregion

    #region TRUE / FALSE
    public static bool operator true(Rectangle r)
    {
        return r.A != 0 && r.B != 0;
    }

    public static bool operator false(Rectangle r)
    {
        return r.A == 0 || r.B == 0;
    }
    #endregion

    #region Type conversion
    public static explicit operator int(Rectangle r)
    {
        return r.A * r.B;
    }
    #endregion
}

internal class Program
{
    static void Main(string[] args)
    {
        Rectangle r1 = new Rectangle(4, 5);
        Rectangle r2 = new Rectangle(2, 3);

        Rectangle r3 = r1 + r2;
        Console.WriteLine(r3);

        int area = (int)r1;
        Console.WriteLine($"Rectangle area: {area}");

        if (r1)
            Console.WriteLine("Rectangle is TRUE");
        else
            Console.WriteLine("Rectangle is FALSE");
    }
}
}