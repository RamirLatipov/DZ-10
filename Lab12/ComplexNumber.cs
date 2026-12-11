class ComplexNumber
{
    public double Real { get; }
    public double Imaginary { get; }
    public ComplexNumber(double real, double imaginary) { Real = real; Imaginary = imaginary; }
    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b) { return new ComplexNumber(a.Real+b.Real, a.Imaginary+b.Imaginary); }
    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b) { return new ComplexNumber(a.Real-b.Real, a.Imaginary-b.Imaginary); }
    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b) { return new ComplexNumber(a.Real*b.Real-a.Imaginary*b.Imaginary, a.Real*b.Imaginary+a.Imaginary*b.Real); }
    public static bool operator ==(ComplexNumber? a, ComplexNumber? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Real.Equals(b.Real) && a.Imaginary.Equals(b.Imaginary);
    }
    public static bool operator !=(ComplexNumber? a, ComplexNumber? b) { return !(a == b); }
    public override bool Equals(object? obj) { return obj is ComplexNumber other && this == other; }
    public override int GetHashCode() { return HashCode.Combine(Real, Imaginary); }
    public override string ToString() { return $"{Real} {(Imaginary < 0 ? "-" : "+")} {Math.Abs(Imaginary)}i"; }
}
