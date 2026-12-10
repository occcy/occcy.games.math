#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290

using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Occcy.Games;

public struct Vec2i :
        IAdditionOperators<Vec2i, Vec2i, Vec2i>,
        ISubtractionOperators<Vec2i, Vec2i, Vec2i>,
        IMultiplyOperators<Vec2i, int, Vec2i>,
        IDivisionOperators<Vec2i, int, Vec2i>,
        IComparisonOperators<Vec2i, Vec2i, bool>,
        IEqualityOperators<Vec2i, Vec2i, bool>,
        IUnaryNegationOperators<Vec2i, Vec2i>,
        IAdditiveIdentity<Vec2i, Vec2i>,
        IMultiplicativeIdentity<Vec2i, Vec2i> {
    public int X;
    public int Y;

    public static readonly Vec2i Zero = new Vec2i(0, 0);
    public static readonly Vec2i One = new Vec2i(1, 1);

    public static Vec2i AdditiveIdentity => Zero;
    public static Vec2i MultiplicativeIdentity => One;

    public Vec2i(int x, int y) {
        X = x;
        Y = y;
    }

    public Vec2i(int[] v) {
        ArgumentNullException.ThrowIfNull(v);
        if(v.Length < 2) throw new ArgumentException($"{nameof(v)} must contain at least 2 items.");
        X = v[0];
        Y = v[1];
    }

    public Vec2i(ReadOnlySpan<int> v) {
        if(v.Length < 2) throw new ArgumentException($"{nameof(v)} must contain at least 2 items.");
        X = v[0];
        Y = v[1];
    }

    public Vec2i((int x, int y) v) {
        X = v.x;
        Y = v.y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2i Add(Vec2i v) => new(X + v.X, Y + v.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2i Sub(Vec2i v) => new(X - v.X, Y - v.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2i Mul(int s) => new(X * s, Y * s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2i Div(int s) => new(X / s, Y / s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2i Neg() => new(-X, -Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly float Len() => MathExt.Sqrt((float)X * X + (float)Y * Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int LenInt() => (int)MathExt.Sqrt((float)X * X + (float)Y * Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly long LenSqr() => (long)X * X + (long)Y * Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Vec2i Norm() {
        int l = LenInt();
        return l <= 0 ? Zero : new(X / l, Y / l);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Dot(Vec2i v1, Vec2i v2) => v1.X * v2.X + v1.Y * v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i Clamp(Vec2i v, Vec2i e1, Vec2i e2) => MathExt.Clamp(v, e1, e2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Dist(Vec2i v1, Vec2i v2) => (v1 - v2).LenInt();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long DistSqr(Vec2i v1, Vec2i v2) => (v1 - v2).LenSqr();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i Lerp(Vec2i a, Vec2i b, float t) => new(a.X + (int)((b.X - a.X) * t), a.Y + (int)((b.Y - a.Y) * t));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i LerpClamped01(Vec2i a, Vec2i b, float t) => Lerp(a, b, MathExt.Clamp01(t));
    /// <remarks>Reflects vector v across the plane with normal vector n. n is normalized.</remarks>
    public static Vec2i Reflect(Vec2i v, Vec2i n) {
        int d = 2 * Dot(v, n);
        return new(v.X - d * n.X, v.Y - d * n.Y);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i operator +(Vec2i v1, Vec2i v2) => v1.Add(v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i operator -(Vec2i v1, Vec2i v2) => v1.Sub(v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i operator *(Vec2i v, int s) => v.Mul(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i operator *(int s, Vec2i v) => v.Mul(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i operator /(Vec2i v, int s) => v.Div(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Vec2i v1, Vec2i v2) => v1.X > v2.X && v1.Y > v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Vec2i v1, Vec2i v2) => v1.X >= v2.X && v1.Y >= v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Vec2i v1, Vec2i v2) => v1.X < v2.X && v1.Y < v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Vec2i v1, Vec2i v2) => v1.X <= v2.X && v1.Y <= v2.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vec2i v1, Vec2i v2) => v1.X.Equals(v2.X) && v1.Y.Equals(v2.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vec2i v1, Vec2i v2) => !(v1 == v2);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec2i operator -(Vec2i v) => v.Neg();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly bool Equals(object? obj) => obj is Vec2i f && f == this;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly int GetHashCode() => HashCode.Combine(X, Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly string ToString() => $"({X.ToString(NumberFormatInfo.InvariantInfo)}; {Y.ToString(NumberFormatInfo.InvariantInfo)})";
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vec2i((int, int) v) => new Vec2i(v);

}

#pragma warning restore IDE0290
#pragma warning restore IDE0130
#pragma warning restore IDE0079