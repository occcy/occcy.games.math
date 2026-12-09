#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290


using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Occcy.Games;

public struct Vec3f :
        IAdditionOperators<Vec3f, Vec3f, Vec3f>,
        ISubtractionOperators<Vec3f, Vec3f, Vec3f>,
        IMultiplyOperators<Vec3f, float, Vec3f>,
        IDivisionOperators<Vec3f, float, Vec3f>,
        IComparisonOperators<Vec3f, Vec3f, bool>,
        IEqualityOperators<Vec3f, Vec3f, bool>,
        IUnaryNegationOperators<Vec3f, Vec3f> ,
        IAdditiveIdentity<Vec3f, Vec3f>,
        IMultiplicativeIdentity<Vec3f, Vec3f>
    {
    public float X;
    public float Y;
    public float Z;

    public static readonly Vec3f Zero = new Vec3f(0, 0, 0);
    public static readonly Vec3f One = new Vec3f(1, 1, 1);

    public static Vec3f AdditiveIdentity => Zero;
    public static Vec3f MultiplicativeIdentity => One;

    public Vec3f(float x, float y, float z) {
        X = x;
        Y = y;
        Z = z;
    }

    public Vec3f(float[] v) {
        ArgumentNullException.ThrowIfNull(v);
        if(v.Length < 3) throw new ArgumentException($"{nameof(v)} must contain at least 3 items.");
        X = v[0];
        Y = v[1];
        Z = v[2];
    }

    public Vec3f(ReadOnlySpan<float> v) {
        if(v.Length < 3) throw new ArgumentException($"{nameof(v)} must contain at least 3 items.");
        X = v[0];
        Y = v[1];
        Z = v[2];
    }

    public Vec3f((float x, float y, float z) v) {
        X = v.x;
        Y = v.y;
        Z = v.z;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Len() => MathExt.Sqrt(X * X + Y * Y + Z * Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float LenSqr() => X * X + Y * Y + Z * Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Norm() {
        float l = Len();
        return l < 1e-7f ? Zero : new(X / l, Y / l, Z / l);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Add(Vec3f v) => new(X + v.X, Y + v.Y, Z + v.Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Sub(Vec3f v) => new(X - v.X, Y - v.Y, Z - v.Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Mul(float s) => new(X * s, Y * s, Z * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Div(float s) => new(X / s, Y / s, Z / s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Neg() => new(-X, -Y, -Z);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Cross(Vec3f v1, Vec3f v2) => new(v1.Y * v2.Z - v1.Z * v2.Y, v1.Z * v2.X - v1.X * v2.Z, v1.X * v2.Y - v1.Y * v2.X);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dot(Vec3f v1, Vec3f v2) => v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Clamp(Vec3f v, Vec3f e1, Vec3f e2) => MathExt.Clamp(v, e1, e2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dist(Vec3f v1, Vec3f v2) => (v1 - v2).Len();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float DistSqr(Vec3f v1, Vec3f v2) => (v1 - v2).LenSqr();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Lerp(Vec3f a, Vec3f b, float t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f LerpClamped01(Vec3f a, Vec3f b, float t) => Lerp(a, b, MathExt.Clamp01(t));
    /// <remarks>Reflects vector v across the plane with normal vector n. n is normalized.</remarks>
    public static Vec3f Reflect(Vec3f v, Vec3f n) {
        float d = 2f * Dot(v, n);
        return new(v.X - d * n.X, v.Y - d * n.Y, v.Z - d * n.Z);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator +(Vec3f v1, Vec3f v2) => v1.Add(v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator -(Vec3f v1, Vec3f v2) => v1.Sub(v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator *(Vec3f v, float s) => v.Mul(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator *(float s, Vec3f v) => v.Mul(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator /(Vec3f v, float s) => v.Div(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Vec3f v1, Vec3f v2) => v1.X > v2.X && v1.Y > v2.Y && v1.Z > v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Vec3f v1, Vec3f v2) => v1.X >= v2.X && v1.Y >= v2.Y && v1.Z >= v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Vec3f v1, Vec3f v2) => v1.X < v2.X && v1.Y < v2.Y && v1.Z < v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Vec3f v1, Vec3f v2) => v1.X <= v2.X && v1.Y <= v2.Y && v1.Z <= v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vec3f v1, Vec3f v2) => v1.X.Equals(v2.X) && v1.Y.Equals(v2.Y) && v1.Z.Equals(v2.Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vec3f v1, Vec3f v2) => !(v1 == v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator -(Vec3f v) => v.Neg();
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly bool Equals(object? obj) => obj is Vec3f f && f == this;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly int GetHashCode() => HashCode.Combine(X, Y, Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly string ToString() => $"({X.ToString(NumberFormatInfo.InvariantInfo)}; {Y.ToString(NumberFormatInfo.InvariantInfo)}; {Z.ToString(NumberFormatInfo.InvariantInfo)})";
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vec3f((float, float, float) v) => new Vec3f(v);
}

#pragma warning restore IDE0290
#pragma warning restore IDE0130
#pragma warning restore IDE0079