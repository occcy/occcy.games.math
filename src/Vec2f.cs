#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290

using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Occcy.Games;

public struct Vec2f :
        IAdditionOperators<Vec2f, Vec2f, Vec2f>,
        ISubtractionOperators<Vec2f, Vec2f, Vec2f>,
        IMultiplyOperators<Vec2f, float, Vec2f>,
        IDivisionOperators<Vec2f, float, Vec2f>,
        IComparisonOperators<Vec2f, Vec2f, bool>,
        IEqualityOperators<Vec2f, Vec2f, bool>,
        IUnaryNegationOperators<Vec2f, Vec2f>,
        IAdditiveIdentity<Vec2f, Vec2f>,
        IMultiplicativeIdentity<Vec2f, Vec2f> 
    {
    public float X;
    public float Y;

    public static readonly Vec2f Zero = new Vec2f(0, 0);
    public static readonly Vec2f One = new Vec2f(1, 1);

    public static Vec2f AdditiveIdentity => Zero;
    public static Vec2f MultiplicativeIdentity => One;

    public Vec2f(float x, float y) {
        X = x;
        Y = y;
    }

    public Vec2f(float[] v) {
        ArgumentNullException.ThrowIfNull(v);
        if(v.Length < 2) throw new ArgumentException($"{nameof(v)} must contain at least 2 items.");
        X = v[0];
        Y = v[1];
    }

    public Vec2f(ReadOnlySpan<float> v) {
        if(v.Length < 2) throw new ArgumentException($"{nameof(v)} must contain at least 2 items.");
        X = v[0];
        Y = v[1];
    }

    public Vec2f((float x, float y) v) {
        X = v.x;
        Y = v.y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Add(Vec2f v) => new(X + v.X, Y + v.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Sub(Vec2f v) => new(X - v.X, Y - v.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Mul(float s) => new(X * s, Y * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Div(float s) => new(X / s, Y / s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Neg() => new(-X, -Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Len() => MathExt.Sqrt(X * X + Y * Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float LenSqr() => X * X + Y * Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Norm() {
        float l = Len();
        return l < 1e-7f ? Zero : new(X / l, Y / l);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dot(Vec2f v1, Vec2f v2) => v1.X * v2.X + v1.Y * v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f Clamp(Vec2f v, Vec2f e1, Vec2f e2) => MathExt.Clamp(v, e1, e2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dist(Vec2f v1, Vec2f v2) => (v1 - v2).Len();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float DistSqr(Vec2f v1, Vec2f v2) => (v1 - v2).LenSqr();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f Lerp(Vec2f a, Vec2f b, float t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f LerpClamped01(Vec2f a, Vec2f b, float t) => Lerp(a, b, MathExt.Clamp01(t));
    /// <remarks>Reflects vector v across the plane with normal vector n. n is normalized.</remarks>
    public static Vec2f Reflect(Vec2f v, Vec2f n) {
        float d = 2f * Dot(v, n);
        return new(v.X - d * n.X, v.Y - d * n.Y);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator +(Vec2f v1, Vec2f v2) => v1.Add(v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator -(Vec2f v1, Vec2f v2) => v1.Sub(v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator *(Vec2f v, float s) => v.Mul(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator *(float s, Vec2f v) => v.Mul(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator /(Vec2f v, float s) => v.Div(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Vec2f v1, Vec2f v2) => v1.X > v2.X && v1.Y > v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Vec2f v1, Vec2f v2) => v1.X >= v2.X && v1.Y >= v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Vec2f v1, Vec2f v2) => v1.X < v2.X && v1.Y < v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Vec2f v1, Vec2f v2) => v1.X <= v2.X && v1.Y <= v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vec2f v1, Vec2f v2) => v1.X.Equals(v2.X) && v1.Y.Equals(v2.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vec2f v1, Vec2f v2) => !(v1==v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator -(Vec2f v) => v.Neg();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly bool Equals(object? obj) => obj is Vec2f f && f == this;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly int GetHashCode() => HashCode.Combine(X, Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly string ToString() => $"({X.ToString(NumberFormatInfo.InvariantInfo)}; {Y.ToString(NumberFormatInfo.InvariantInfo)})";
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vec2f((float, float) v) => new Vec2f(v);

}

#pragma warning restore IDE0290
#pragma warning restore IDE0130
#pragma warning restore IDE0079