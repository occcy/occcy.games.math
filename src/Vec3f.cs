#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290


using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Occcy.Games;

public struct Vec3f :
        IAdditionOperators<Vec3f, Vec3f, Vec3f>,
        ISubtractionOperators<Vec3f, Vec3f, Vec3f>,
        IMultiplyOperators<Vec3f, float, Vec3f>,
        IDivisionOperators<Vec3f, float, Vec3f>,
        IComparisonOperators<Vec3f, Vec3f, bool>,
        IEqualityOperators<Vec3f, Vec3f, bool> 
    {
    public float X;
    public float Y;
    public float Z;

    public static readonly Vec3f Zero = new Vec3f(0, 0, 0);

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

    public Vec3f((float x, float y, float z) v) {
        X = v.x;
        Y = v.y;
        Z = v.z;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Len() => MathExt.Sqrt(X * X + Y * Y + Z * Z);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Len(Vec3f v) => v.Len();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float LenSqr() => X * X + Y * Y + Z * Z;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float LenSqr(Vec3f v) => v.LenSqr();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Norm() {
        float l = Len();
        return l < 1e-7f ? Zero : new(X / l, Y / l, Z / l);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Norm(Vec3f v) => v.Norm();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Add(Vec3f v) => new(X + v.X, Y + v.Y, Z + v.Z);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Add(Vec3f v1, Vec3f v2) => new(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Sub(Vec3f v) => new(X - v.X, Y - v.Y, Z - v.Z);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Sub(Vec3f v1, Vec3f v2) => new(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Mul(float s) => new(X * s, Y * s, Z * s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Mul(Vec3f v1, float s) => v1.Mul(s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Div(float s) => new(X / s, Y / s, Z / s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Div(Vec3f v1, float s) => v1.Div(s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Cross(Vec3f v) => new(Y * v.Z - Z * v.Y, Z * v.X - X * v.Z, X * v.Y - Y * v.X);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Cross(Vec3f v1, Vec3f v2) => v1.Cross(v2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Dot(Vec3f v) => X * v.X + Y * v.Y + Z * v.Z;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dot(Vec3f v1, Vec3f v2) => v1.Dot(v2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec3f Clamp(Vec3f e1, Vec3f e2) => MathExt.Clamp(this, e1, e2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f Clamp(Vec3f v, Vec3f e1, Vec3f e2) => MathExt.Clamp(v, e1, e2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator +(Vec3f v1, Vec3f v2) => Sub(v1, v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator -(Vec3f v1, Vec3f v2) => Sub(v1, v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator *(Vec3f v1, float s) => Mul(v1, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec3f operator /(Vec3f v1, float s) => Div(v1, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Vec3f v1, Vec3f v2) => v1.X > v2.X && v1.Y > v2.Y && v1.Z > v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Vec3f v1, Vec3f v2) => v1.X >= v2.X && v1.Y >= v2.Y && v1.Z >= v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Vec3f v1, Vec3f v2) => v1.X < v2.X && v1.Y < v2.Y && v1.Z < v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Vec3f v1, Vec3f v2) => v1.X <= v2.X && v1.Y <= v2.Y && v1.Z <= v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vec3f v1, Vec3f v2) => v1.X == v2.X && v1.Y == v2.Y && v1.Z == v2.Z;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vec3f v1, Vec3f v2) => !(v1 == v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly bool Equals(object? obj) => obj is Vec3f f && f == this;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly int GetHashCode() => HashCode.Combine(X, Y, Z);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly string ToString() => $"({X}; {Y}; {Z})";
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vec3f((float, float, float) v) => new Vec3f(v);
}

#pragma warning restore IDE0290
#pragma warning restore IDE0130
#pragma warning restore IDE0079