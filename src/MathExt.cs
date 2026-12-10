#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290

using System.Numerics;
using System.Runtime.CompilerServices;

namespace Occcy.Games;

public static class MathExt {
    public const float PI_F = 3.1415926535897932384626433832795f;
    public const float DEG_TO_RAD_F =  0.017453292519943295769236907684f;
    public const float RAD_TO_DEG_F = 57.295779513082320876798154814105f;
    
    public const double PI_D = 3.1415926535897932384626433832795;
    public const double DEG_TO_RAD_D =  0.017453292519943295769236907684;
    public const double RAD_TO_DEG_D = 57.295779513082320876798154814105;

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
        => Min(Min(v1, v2), v3);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(T v1, T v2) where T : IComparisonOperators<T, T, bool>
        => v1 > v2 ? v1 : v2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(T v1, T v2, T v3) where T : IComparisonOperators<T, T, bool>
        => Max(Max(v1, v2), v3);

    public static T Lerp<T>(T e1, T e2, T t) where T: IFloatingPointIeee754<T>
        => e1 + (e2 - e1) * Clamp01(t);

    public static T LerpUnclamped<T>(T e1, T e2, T t) where T: IFloatingPointIeee754<T>
        => e1 + (e2 - e1) * t;

    public static T InvLerp<T>(T e1, T e2, T v) where T : IFloatingPointIeee754<T> {
        T d = e2 - e1;
        if (d == T.Zero) return T.Zero;
        return Clamp01((v - e1) / d);
    }

    public static T InvLerpUnclamped<T>(T e1, T e2, T v) where T : IFloatingPointIeee754<T> {
        T d = e2 - e1;
        if (d == T.Zero) return T.Zero;
        return (v - e1) / d;
    }

    public static T Remap<T>(T ie1, T ie2, T oe1, T oe2, T v) where T : IFloatingPointIeee754<T> 
        => Lerp(oe1, oe2, InvLerp(ie1, ie2, v));

    public static T Step<T>(T e, T v) where T : IFloatingPointIeee754<T> 
        => v < e ? T.Zero : T.One;

    public static T SmoothStep<T>(T e1, T e2, T v) where T : IFloatingPointIeee754<T> {
        T d = e2 - e1;
        if (Abs(d) < T.Epsilon) return v < e1 ? T.Zero : T.One;
        T t = Clamp01((v - e1) / d);
        return t * t * (T.CreateChecked(3) - T.CreateChecked(2) * t);
    }

    public static T Abs<T>(T v) where T : INumberBase<T> => T.Abs(v);

    public static T Sin<T>(T x) where T : ITrigonometricFunctions<T>
        => T.Sin(x);

    public static T Cos<T>(T x) where T : ITrigonometricFunctions<T>
        => T.Cos(x);
    
    public static T Tan<T>(T x) where T : ITrigonometricFunctions<T>
        => T.Tan(x);

    public static T Asin<T>(T x) where T : ITrigonometricFunctions<T>
        => T.Asin(x);

    public static T Acos<T>(T x) where T : ITrigonometricFunctions<T>
        => T.Acos(x);
    
    public static T Atan<T>(T x) where T : ITrigonometricFunctions<T>
        => T.Atan(x);

    public static T Atan2<T>(T y, T x) where T : IFloatingPointIeee754<T>
        => T.Atan2(y, x);

    public static T Sqrt<T>(T x) where T : IRootFunctions<T> 
        => T.Sqrt(x);
    
    public static T Sqr<T>(T x)  where T : IMultiplyOperators<T, T, T> 
        => x * x;
}

#pragma warning restore IDE0130
