#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290

using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Occcy.Games;

public struct Vec4f :
        IAdditionOperators<Vec4f, Vec4f, Vec4f>,
        ISubtractionOperators<Vec4f, Vec4f, Vec4f>,
        IMultiplyOperators<Vec4f, float, Vec4f>,
        IDivisionOperators<Vec4f, float, Vec4f>,
        IComparisonOperators<Vec4f, Vec4f, bool>,
        IEqualityOperators<Vec4f, Vec4f, bool> ,
        IUnaryNegationOperators<Vec4f, Vec4f>,
        IAdditiveIdentity<Vec4f, Vec4f>,
        IMultiplicativeIdentity<Vec4f, Vec4f> 
    {
    public float X;
    public float Y;
    public float Z;
    public float W;

    public static readonly Vec4f Zero = new Vec4f(0, 0, 0, 0);
    public static readonly Vec4f One = new Vec4f(1, 1, 1, 1);

    public static Vec4f AdditiveIdentity => Zero;
    public static Vec4f MultiplicativeIdentity => One;

    public Vec4f(float x, float y, float z, float w) {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    public Vec4f(float[] v) {
        ArgumentNullException.ThrowIfNull(v);
        if(v.Length < 4) throw new ArgumentException($"{nameof(v)} must contain at least 4 items.");
        X = v[0];
        Y = v[1];
        Z = v[2];
        W = v[3];
    }

    public Vec4f(ReadOnlySpan<float> v) {
        if(v.Length < 4) throw new ArgumentException($"{nameof(v)} must contain at least 4 items.");
        X = v[0];
        Y = v[1];
        Z = v[2];
        W = v[3];
    }

    public Vec4f((float x, float y, float z, float w) v) {
        X = v.x;
        Y = v.y;
        Z = v.z;
        W = v.w;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Len() => MathExt.Sqrt(X * X + Y * Y + Z * Z + W * W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float LenSqr() => X * X + Y * Y + Z * Z + W * W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Norm() {
        float l = Len();
        return l < 1e-7f ? Zero : new(X / l, Y / l, Z / l, W / l);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Add(Vec4f v) => new(X + v.X, Y + v.Y, Z + v.Z, W + v.W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Sub(Vec4f v) => new(X - v.X, Y - v.Y, Z - v.Z, W - v.W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Mul(float s) => new(X * s, Y * s, Z * s, W * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Div(float s) => new(X / s, Y / s, Z / s, W / s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Neg() => new(-X, -Y, -Z, -W);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dot(Vec4f v1, Vec4f v2) => v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z + v1.W * v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f Clamp(Vec4f v, Vec4f e1, Vec4f e2) => MathExt.Clamp(v, e1, e2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dist(Vec4f v1, Vec4f v2) => (v1 - v2).Len();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float DistSqr(Vec4f v1, Vec4f v2) => (v1 - v2).LenSqr();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f Lerp(Vec4f v1, Vec4f v2, float t) => new(v1.X + (v2.X - v1.X) * t, v1.Y + (v2.Y - v1.Y) * t, v1.Z + (v2.Z - v1.Z) * t, v1.W + (v2.W - v1.W) * t);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f LerpClamped01(Vec4f v1, Vec4f v2, float t) => Lerp(v1, v2, MathExt.Clamp01(t));
    /// <remarks>Reflects vector v across the plane with normal vector n. n is normalized.</remarks>
    public static Vec4f Reflect(Vec4f v, Vec4f n) {
        float d = 2f * Dot(v, n);
        return new(v.X - d * n.X, v.Y - d * n.Y, v.Z - d * n.Z, v.W - d * n.W);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator +(Vec4f v1, Vec4f v2) => v1.Add(v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator -(Vec4f v1, Vec4f v2) => v1.Sub(v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator *(Vec4f v1, float s) => v1.Mul(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator *(float s, Vec4f v) => v.Mul(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator /(Vec4f v1, float s) => v1.Div(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Vec4f v1, Vec4f v2) => v1.X > v2.X && v1.Y > v2.Y && v1.Z > v2.Z && v1.W > v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Vec4f v1, Vec4f v2) => v1.X >= v2.X && v1.Y >= v2.Y && v1.Z >= v2.Z && v1.W >= v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Vec4f v1, Vec4f v2) => v1.X < v2.X && v1.Y < v2.Y && v1.Z < v2.Z && v1.W < v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Vec4f v1, Vec4f v2) => v1.X <= v2.X && v1.Y <= v2.Y && v1.Z <= v2.Z && v1.W <= v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vec4f v1, Vec4f v2) => v1.X.Equals(v2.X) && v1.Y.Equals(v2.Y) && v1.Z.Equals(v2.Z) && v1.W.Equals(v2.W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vec4f v1, Vec4f v2) => !(v1 == v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator -(Vec4f v) => v.Neg();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly bool Equals(object? obj) => obj is Vec4f f && f == this;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly int GetHashCode() => HashCode.Combine(X, Y, Z, W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly string ToString() => $"({X.ToString(NumberFormatInfo.InvariantInfo)}; {Y.ToString(NumberFormatInfo.InvariantInfo)}; {Z.ToString(NumberFormatInfo.InvariantInfo)}; {W.ToString(NumberFormatInfo.InvariantInfo)})";
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vec4f((float, float, float, float) v) => new Vec4f(v);
}

#pragma warning restore IDE0290
#pragma warning restore IDE0130
#pragma warning restore IDE0079