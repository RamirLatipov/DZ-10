class Rational
{
    public long Numerator { get; }
    public long Denominator { get; }
    public Rational(long numerator, long denominator)
    {
        if (denominator == 0) throw new DivideByZeroException("Знаменатель не может быть равен нулю.");
        if (denominator < 0) { numerator = -numerator; denominator = -denominator; }
        long gcd = GreatestCommonDivisor(Math.Abs(numerator), denominator);
        Numerator = numerator / gcd; Denominator = denominator / gcd;
    }
    private static long GreatestCommonDivisor(long a, long b)
    {
        while (b != 0) { long remainder = a % b; a = b; b = remainder; }
        return a;
    }
    public static Rational operator +(Rational a, Rational b) { return new Rational(a.Numerator*b.Denominator+b.Numerator*a.Denominator, a.Denominator*b.Denominator); }
    public static Rational operator -(Rational a, Rational b) { return new Rational(a.Numerator*b.Denominator-b.Numerator*a.Denominator, a.Denominator*b.Denominator); }
    public static Rational operator *(Rational a, Rational b) { return new Rational(a.Numerator*b.Numerator, a.Denominator*b.Denominator); }
    public static Rational operator /(Rational a, Rational b) { return new Rational(a.Numerator*b.Denominator, a.Denominator*b.Numerator); }
    public static Rational operator %(Rational a, Rational b)
    {
        Rational quotient = a / b;
        long whole = quotient.Numerator / quotient.Denominator;
        return a - new Rational(whole, 1) * b;
    }
    public static Rational operator ++(Rational a) { return a + new Rational(1, 1); }
    public static Rational operator --(Rational a) { return a - new Rational(1, 1); }
    public static bool operator ==(Rational? a, Rational? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Numerator == b.Numerator && a.Denominator == b.Denominator;
    }
    public static bool operator !=(Rational? a, Rational? b) { return !(a == b); }
    public static bool operator <(Rational a, Rational b) { return a.Numerator*b.Denominator < b.Numerator*a.Denominator; }
    public static bool operator >(Rational a, Rational b) { return a.Numerator*b.Denominator > b.Numerator*a.Denominator; }
    public static bool operator <=(Rational a, Rational b) { return !(a > b); }
    public static bool operator >=(Rational a, Rational b) { return !(a < b); }
    public static implicit operator Rational(int value) { return new Rational(value, 1); }
    public static explicit operator int(Rational value) { return checked((int)(value.Numerator / value.Denominator)); }
    public static explicit operator float(Rational value) { return (float)((double)value.Numerator / (double)value.Denominator); }
    public static explicit operator Rational(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value)) throw new ArgumentException("Число должно быть конечным.");
        // Ограничиваем точность до шести знаков после запятой.
        const int scale = 1000000;
        long numerator = checked((long)Math.Round((double)value * scale));
        return new Rational(numerator, scale);
    }
    public override bool Equals(object? obj) { return obj is Rational other && this == other; }
    public override int GetHashCode() { return HashCode.Combine(Numerator, Denominator); }
    public override string ToString() { return $"{Numerator}/{Denominator}"; }
}
