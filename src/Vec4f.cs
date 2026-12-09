#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290

using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Occcy.Games;

public struct Vec4f :
        IAdditionOperators<Vec4f, Vec4f, Vec4f>,
        ISubtractionOperators<Vec4f, Vec4f, Vec4f>,
        IMultiplyOperators<Vec4f, float, Vec4f>,
        IDivisionOperators<Vec4f, float, Vec4f>,
        IComparisonOperators<Vec4f, Vec4f, bool>,
        IEqualityOperators<Vec4f, Vec4f, bool> 
    {
    public float X;
    public float Y;
    public float Z;
    public float W;

    public static readonly Vec4f Zero = new Vec4f(0, 0, 0, 0);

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

    public Vec4f((float x, float y, float z, float w) v) {
        X = v.x;
        Y = v.y;
        Z = v.z;
        W = v.w;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Len() => MathExt.Sqrt(X * X + Y * Y + Z * Z + W * W);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Len(Vec4f v) => v.Len();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float LenSqr() => X * X + Y * Y + Z * Z + W * W;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float LenSqr(Vec4f v) => v.LenSqr();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Norm() {
        float l = Len();
        return l < 1e-7f ? Zero : new(X / l, Y / l, Z / l, W / l);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f Norm(Vec4f v) => v.Norm();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Add(Vec4f v) => new(X + v.X, Y + v.Y, Z + v.Z, W + v.W);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f Add(Vec4f v1, Vec4f v2) => new(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z, v1.W + v2.W);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Sub(Vec4f v) => new(X - v.X, Y - v.Y, Z - v.Z, W - v.W);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f Sub(Vec4f v1, Vec4f v2) => new(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z, v1.W - v2.W);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Mul(float s) => new(X * s, Y * s, Z * s, W * s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f Mul(Vec4f v1, float s) => v1.Mul(s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Div(float s) => new(X / s, Y / s, Z / s, W / s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f Div(Vec4f v1, float s) => v1.Div(s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Dot(Vec4f v) => X * v.X + Y * v.Y + Z * v.Z + W * v.W;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dot(Vec4f v1, Vec4f v2) => v1.Dot(v2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec4f Clamp(Vec4f e1, Vec4f e2) => MathExt.Clamp(this, e1, e2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f Clamp(Vec4f v, Vec4f e1, Vec4f e2) => MathExt.Clamp(v, e1, e2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator +(Vec4f v1, Vec4f v2) => Sub(v1, v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator -(Vec4f v1, Vec4f v2) => Sub(v1, v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator *(Vec4f v1, float s) => Mul(v1, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec4f operator /(Vec4f v1, float s) => Div(v1, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Vec4f v1, Vec4f v2) => v1.X > v2.X && v1.Y > v2.Y && v1.Z > v2.Z && v1.W > v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Vec4f v1, Vec4f v2) => v1.X >= v2.X && v1.Y >= v2.Y && v1.Z >= v2.Z && v1.W >= v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Vec4f v1, Vec4f v2) => v1.X < v2.X && v1.Y < v2.Y && v1.Z < v2.Z && v1.W < v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Vec4f v1, Vec4f v2) => v1.X <= v2.X && v1.Y <= v2.Y && v1.Z <= v2.Z && v1.W <= v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vec4f v1, Vec4f v2) => v1.X == v2.X && v1.Y == v2.Y && v1.Z == v2.Z && v1.W == v2.W;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vec4f v1, Vec4f v2) => !(v1 == v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly bool Equals(object? obj) => obj is Vec4f f && f == this;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly int GetHashCode() => HashCode.Combine(X, Y, Z, W);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly string ToString() => $"({X}; {Y}; {Z}; {W})";
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vec4f((float, float, float, float) v) => new Vec4f(v);
}

#pragma warning restore IDE0290
#pragma warning restore IDE0130
#pragma warning restore IDE0079