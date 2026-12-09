#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290

using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Occcy.Games;

public struct Vec2f :
        IAdditionOperators<Vec2f, Vec2f, Vec2f>,
        ISubtractionOperators<Vec2f, Vec2f, Vec2f>,
        IMultiplyOperators<Vec2f, float, Vec2f>,
        IDivisionOperators<Vec2f, float, Vec2f>,
        IComparisonOperators<Vec2f, Vec2f, bool>,
        IEqualityOperators<Vec2f, Vec2f, bool>
    {
    public float X;
    public float Y;


    public static readonly Vec2f Zero = new Vec2f(0, 0);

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

    public Vec2f((float x, float y) v) {
        X = v.x;
        Y = v.y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Len() => MathExt.Sqrt(X * X + Y * Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Len(Vec2f v) => v.Len();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float LenSqr() => X * X + Y * Y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float LenSqr(Vec2f v) => v.LenSqr();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Norm() {
        float l = Len();
        return l < 1e-7f ? Zero : new(X / l, Y / l);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f Norm(Vec2f v) => v.Norm();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Add(Vec2f v) => new(X + v.X, Y + v.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f Add(Vec2f v1, Vec2f v2) => new(v1.X + v2.X, v1.Y + v2.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Sub(Vec2f v) => new(X - v.X, Y - v.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f Sub(Vec2f v1, Vec2f v2) => new(v1.X - v2.X, v1.Y - v2.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Mul(float s) => new(X * s, Y * s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f Mul(Vec2f v1, float s) => v1.Mul(s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Div(float s) => new(X / s, Y / s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f Div(Vec2f v1, float s) => v1.Div(s);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Dot(Vec2f v) => X * v.X + Y * v.Y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dot(Vec2f v1, Vec2f v2) => v1.Dot(v2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2f Clamp(Vec2f e1, Vec2f e2) => MathExt.Clamp(this, e1, e2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f Clamp(Vec2f v, Vec2f e1, Vec2f e2) => MathExt.Clamp(v, e1, e2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator +(Vec2f v1, Vec2f v2) => Sub(v1, v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator -(Vec2f v1, Vec2f v2) => Sub(v1, v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator *(Vec2f v1, float s) => Mul(v1, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2f operator /(Vec2f v1, float s) => Div(v1, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Vec2f v1, Vec2f v2) => v1.X > v2.X && v1.Y > v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Vec2f v1, Vec2f v2) => v1.X >= v2.X && v1.Y >= v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Vec2f v1, Vec2f v2) => v1.X < v2.X && v1.Y < v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Vec2f v1, Vec2f v2) => v1.X <= v2.X && v1.Y <= v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vec2f v1, Vec2f v2) => v1.X == v2.X && v1.Y == v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vec2f v1, Vec2f v2) => !(v1==v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly bool Equals(object? obj) => obj is Vec2f f && f == this;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly int GetHashCode() => HashCode.Combine(X, Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly string ToString() => $"({X}; {Y})";
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vec2f((float, float) v) => new Vec2f(v);
}

#pragma warning restore IDE0290
#pragma warning restore IDE0130
#pragma warning restore IDE0079