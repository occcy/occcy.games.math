#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290


using System.Numerics;
using System.Runtime.CompilerServices;

using SMath = System.Math;
using SMathF = System.MathF;

namespace Occcy.Games;

public static class MathExt {

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Clamp01<T>(T v) where T : INumberBase<T>, IComparisonOperators<T, T, bool>
        => v < T.Zero ? T.Zero : v > T.One ? T.One : v;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Clamp<T>(T v, T e1, T e2) where T : IComparisonOperators<T, T, bool>
        => v < e1 ? e1 : v > e2 ? e2 : v;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Min<T>(T v1, T v2) where T : IComparisonOperators<T, T, bool>
        => v1 < v2 ? v1 : v2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Min<T>(T v1, T v2, T v3) where T : IComparisonOperators<T, T, bool>
        => v1 < v2 && v1 < v3 ? v1 : v2 < v1 && v2 < v3 ? v2 : v3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(T v1, T v2) where T : IComparisonOperators<T, T, bool>
        => v1 > v2 ? v1 : v2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(T v1, T v2, T v3) where T : IComparisonOperators<T, T, bool>
        => v1 > v2 && v1 > v3 ? v1 : v2 > v1 && v2 > v3 ? v2 : v3;


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Sqrt(float r) => SMathF.Sqrt(r);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Sqrt(double r) => SMath.Sqrt(r);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Sqr(float r) => r * r;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Sqr(double r) => r * r;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Sin(float r) => SMathF.Sin(r);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Sin(double r) => SMath.Sin(r);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Cos(float r) => SMathF.Cos(r);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Cos(double r) => SMath.Cos(r);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Tan(float r) => SMathF.Tan(r);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Tan(double r) => SMath.Tan(r);
}

#pragma warning restore IDE0130