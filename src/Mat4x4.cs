#pragma warning disable IDE0079
#pragma warning disable IDE0130
#pragma warning disable IDE0290

using System;

namespace Occcy.Games;

public struct Mat4x4 {
    public float M11;
    public float M12;
    public float M13;
    public float M14;
    public float M21;
    public float M22;
    public float M23;
    public float M24;
    public float M31;
    public float M32;
    public float M33;
    public float M34;
    public float M41;
    public float M42;
    public float M43;
    public float M44;

    private float[]? _m;     // redundant data for increasing speed

    public Mat4x4(
        float m11, float m12, float m13, float m14, float m21, float m22, float m23,
        float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44) {
        M11 = m11;
        M12 = m12;
        M13 = m13;
        M14 = m14;
        M21 = m21;
        M22 = m22;
        M23 = m23;
        M24 = m24;
        M31 = m31;
        M32 = m32;
        M33 = m33;
        M34 = m34;
        M41 = m41;
        M42 = m42;
        M43 = m43;
        M44 = m44;
        _m = [m11, m12, m13, m14, m21, m22, m23, m24, m31, m32, m33, m34, m41, m42, m43, m44];
    }

    public Mat4x4(float[] m) {
        ArgumentNullException.ThrowIfNull(m);
        if(m.Length != 16) throw new ArgumentException($"{nameof(m)} must have exactly 16 elements.");
        M11 = m[0];
        M12 = m[1];
        M13 = m[2];
        M14 = m[3];
        M21 = m[4];
        M22 = m[5];
        M23 = m[6];
        M24 = m[7];
        M31 = m[8];
        M32 = m[9];
        M33 = m[10];
        M34 = m[11];
        M41 = m[12];
        M42 = m[13];
        M43 = m[14];
        M44 = m[15];
        _m = [.. m];
    }

    public static readonly Mat4x4 Identity = new Mat4x4(
        1.0f, 0.0f, 0.0f, 0.0f,
        0.0f, 1.0f, 0.0f, 0.0f,
        0.0f, 0.0f, 1.0f, 0.0f,
        0.0f, 0.0f, 0.0f, 1.0f);

    public static readonly Mat4x4 Zero = new Mat4x4(
        0.0f, 0.0f, 0.0f, 0.0f,
        0.0f, 0.0f, 0.0f, 0.0f,
        0.0f, 0.0f, 0.0f, 0.0f,
        0.0f, 0.0f, 0.0f, 0.0f);


    public static Mat4x4 CreateTranslation(Vec3f t) {
        Mat4x4 res = Mat4x4.Identity;
        res.M41 = t.X;
        res.M42 = t.Y;
        res.M43 = t.Z;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateTranslation(float x, float y, float z) {
        return CreateTranslation(new Vec3f(x, y, z));
    }

    public static Mat4x4 CreateScale(Vec3f s) {
        Mat4x4 res = Mat4x4.Identity;
        res.M11 = s.X;
        res.M22 = s.Y;
        res.M33 = s.Z;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateScale(float x, float y, float z) {
        return CreateScale(new Vec3f(x, y, z));
    }

    public static Mat4x4 CreateFromYawPitchRoll(float yaw, float pitch, float roll) {
        Vec3f euler = new Vec3f(pitch, yaw, roll);
        return CreateFromYawPitchRoll(euler);
    }

    public static Mat4x4 CreateFromYawPitchRoll(Vec3f euler) {
        float cosY = MathExt.Cos(euler.Y);     // Yaw
        float sinY = MathExt.Sin(euler.Y);
        float cosP = MathExt.Cos(euler.X);     // Pitch
        float sinP = MathExt.Sin(euler.X);
        float cosR = MathExt.Cos(euler.Z);     // Roll
        float sinR = MathExt.Sin(euler.Z);

        Mat4x4 res = Mat4x4.Identity;
        res.M11 = cosY * cosR + sinY * sinP * sinR;
        res.M21 = cosR * sinY * sinP - sinR * cosY;
        res.M31 = cosP * sinY;
        res.M12 = cosP * sinR;
        res.M22 = cosR * cosP;
        res.M32 = -sinP;
        res.M13 = sinR * cosY * sinP - sinY * cosR;
        res.M23 = sinY * sinR + cosR * cosY * sinP;
        res.M33 = cosP * cosY;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateRotX(float rad) {
        Mat4x4 res = Mat4x4.Identity;
        res.M22 = MathExt.Cos(rad);
        res.M23 = MathExt.Sin(rad);
        res.M32 = -res.M23;
        res.M33 = res.M22;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateRotY(float rad) {
        Mat4x4 res = Mat4x4.Identity;
        res.M11 = MathExt.Cos(rad);
        res.M13 = MathExt.Sin(rad);
        res.M31 = -res.M13;
        res.M33 = res.M11;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateRotZ(float rad) {
        Mat4x4 res = Mat4x4.Identity;
        res.M11 = MathExt.Cos(rad);
        res.M12 = MathExt.Sin(rad);
        res.M21 = -res.M12;
        res.M22 = res.M11;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateOrtho(float w, float h, float near_plane_dist, float far_plane_dist) {
        Mat4x4 res = Mat4x4.Zero;
        res.M11 = 2.0f / w;
        res.M22 = -2.0f / h;
        res.M33 = 1.0f / (near_plane_dist - far_plane_dist);
        res.M43 = near_plane_dist / (near_plane_dist - far_plane_dist);
        res.M44 = 1.0f;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateOrtho(float l, float r, float t, float b, float near_plane_dist, float far_plane_dist) {
        Mat4x4 res = Mat4x4.Zero;
        res.M11 = 2.0f / (r - l);
        res.M22 = 2.0f / (t - b);
        res.M33 = 1.0f / (near_plane_dist - far_plane_dist);
        res.M41 = (l + r) / (l - r);
        res.M42 = (t + b) / (b - t);
        res.M43 = near_plane_dist / (near_plane_dist - far_plane_dist);
        res.M44 = 1.0f;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreatePersp(float w, float h, float near_plane_dist, float far_plane_dist) {
        Mat4x4 res = Mat4x4.Zero;
        res.M11 = (2.0f * near_plane_dist) / w;
        res.M22 = (2.0f * near_plane_dist) / h;
        res.M33 = far_plane_dist / (near_plane_dist - far_plane_dist);
        res.M34 = -1.0f;
        res.M43 = ((near_plane_dist * far_plane_dist) / (near_plane_dist - far_plane_dist));
        res._m = null;
        return res;
    }

    public static Mat4x4 CreatePerspFOV(float fovRad, float aspect, float near, float far) {
        float num = 1f / MathExt.Tan(fovRad * 0.5f);
        float num9 = num / aspect;
        Mat4x4 res = Mat4x4.Zero;
        res.M11 = num9;
        res.M12 = res.M13 = res.M14 = 0;
        res.M22 = num;
        res.M21 = res.M23 = res.M24 = 0;
        res.M31 = res.M32 = 0f;
        res.M33 = far / (near - far);
        res.M34 = -1;
        res.M41 = res.M42 = res.M44 = 0;
        res.M43 = (near * far) / (near - far);
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateLookAt(Vec3f camPos, Vec3f camDst, Vec3f camUp) {
        Vec3f v = Vec3f.Norm(camPos - camDst);
        Vec3f v2 = Vec3f.Norm(Vec3f.Cross(camUp, v));
        Vec3f v3 = Vec3f.Cross(v, v2);
        Mat4x4 res = Mat4x4.Zero;
        res.M11 = v2.X;
        res.M12 = v3.X;
        res.M13 = v.X;
        res.M14 = 0f;
        res.M21 = v2.Y;
        res.M22 = v3.Y;
        res.M23 = v.Y;
        res.M24 = 0f;
        res.M31 = v2.Z;
        res.M32 = v3.Z;
        res.M33 = v.Z;
        res.M34 = 0f;
        res.M41 = -Vec3f.Dot(v2, camPos);
        res.M42 = -Vec3f.Dot(v3, camPos);
        res.M43 = -Vec3f.Dot(v, camPos);
        res.M44 = 1f;
        res._m = null;
        return res;
    }

    public static Mat4x4 CreateFromAxisAngle(Vec3f a, float rad) {
        float x = a.X;
        float y = a.Y;
        float z = a.Z;
        float num2 = MathExt.Sin(rad);
        float num = MathExt.Cos(rad);
        float num11 = x * x;
        float num10 = y * y;
        float num9 = z * z;
        float num8 = x * y;
        float num7 = x * z;
        float num6 = y * z;
        Mat4x4 res = Zero;
        res.M11 = num11 + (num * (1f - num11));
        res.M12 = (num8 - (num * num8)) + (num2 * z);
        res.M13 = (num7 - (num * num7)) - (num2 * y);
        res.M14 = 0;
        res.M21 = (num8 - (num * num8)) - (num2 * z);
        res.M22 = num10 + (num * (1f - num10));
        res.M23 = (num6 - (num * num6)) + (num2 * x);
        res.M24 = 0;
        res.M31 = (num7 - (num * num7)) + (num2 * y);
        res.M32 = (num6 - (num * num6)) - (num2 * x);
        res.M33 = num9 + (num * (1f - num9));
        res.M34 = 0;
        res.M41 = 0;
        res.M42 = 0;
        res.M43 = 0;
        res.M44 = 1;
        res._m = null;
        return res;
    }

    public readonly Mat4x4 Add(Mat4x4 m) {
        return new Mat4x4(
            M11 + m.M11, M12 + m.M12, M13 + m.M13, M14 + m.M14,
            M21 + m.M21, M22 + m.M22, M23 + m.M23, M24 + m.M24,
            M31 + m.M31, M32 + m.M32, M33 + m.M33, M34 + m.M34,
            M41 + m.M41, M42 + m.M42, M43 + m.M43, M44 + m.M44);
    }

    public readonly Mat4x4 Sub(Mat4x4 m) {
        return new Mat4x4(
            M11 - m.M11, M12 - m.M12, M13 - m.M13, M14 - m.M14,
            M21 - m.M21, M22 - m.M22, M23 - m.M23, M24 - m.M24,
            M31 - m.M31, M32 - m.M32, M33 - m.M33, M34 - m.M34,
            M41 - m.M41, M42 - m.M42, M43 - m.M43, M44 - m.M44);
    }

    public readonly Mat4x4 Mul(Mat4x4 m) {
        return new Mat4x4(
            M11 * m.M11 + M12 * m.M21 + M13 * m.M31 + M14 * m.M41,
            M11 * m.M12 + M12 * m.M22 + M13 * m.M32 + M14 * m.M42,
            M11 * m.M13 + M12 * m.M23 + M13 * m.M33 + M14 * m.M43,
            M11 * m.M14 + M12 * m.M24 + M13 * m.M34 + M14 * m.M44,
            M21 * m.M11 + M22 * m.M21 + M23 * m.M31 + M24 * m.M41,
            M21 * m.M12 + M22 * m.M22 + M23 * m.M32 + M24 * m.M42,
            M21 * m.M13 + M22 * m.M23 + M23 * m.M33 + M24 * m.M43,
            M21 * m.M14 + M22 * m.M24 + M23 * m.M34 + M24 * m.M44,
            M31 * m.M11 + M32 * m.M21 + M33 * m.M31 + M34 * m.M41,
            M31 * m.M12 + M32 * m.M22 + M33 * m.M32 + M34 * m.M42,
            M31 * m.M13 + M32 * m.M23 + M33 * m.M33 + M34 * m.M43,
            M31 * m.M14 + M32 * m.M24 + M33 * m.M34 + M34 * m.M44,
            M41 * m.M11 + M42 * m.M21 + M43 * m.M31 + M44 * m.M41,
            M41 * m.M12 + M42 * m.M22 + M43 * m.M32 + M44 * m.M42,
            M41 * m.M13 + M42 * m.M23 + M43 * m.M33 + M44 * m.M43,
            M41 * m.M14 + M42 * m.M24 + M43 * m.M34 + M44 * m.M44);
    }

    public readonly Mat4x4 Mul(float s) {
        return new Mat4x4(
            M11 * s, M12 * s, M13 * s, M14 * s,
            M21 * s, M22 * s, M23 * s, M24 * s,
            M31 * s, M32 * s, M33 * s, M34 * s,
            M41 * s, M42 * s, M43 * s, M44 * s);
    }

    public readonly Vec2f Mul(Vec2f v) {
        return new Vec2f(
            v.X * M11 + v.Y * M21 + M41,
            v.X * M12 + v.Y * M22 + M42);
    }

    public readonly Vec3f Mul(Vec3f v) {
        return new Vec3f(
            v.X * M11 + v.Y * M21 + v.Z * M31 + M41,
            v.X * M12 + v.Y * M22 + v.Z * M32 + M42,
            v.X * M13 + v.Y * M23 + v.Z * M33 + M43);
    }

    public readonly Vec4f Mul(Vec4f v) {
        return new Vec4f(
            v.X * M11 + v.Y * M21 + v.Z * M31 + v.W * M41,
            v.X * M12 + v.Y * M22 + v.Z * M32 + v.W * M42,
            v.X * M13 + v.Y * M23 + v.Z * M33 + v.W * M43,
            v.X * M14 + v.Y * M24 + v.Z * M34 + v.W * M44);
    }

    public readonly bool Inv(out Mat4x4 result) {
        float a = M11, b = M12, c = M13, d = M14;
        float e = M21, f = M22, g = M23, h = M24;
        float i = M31, j = M32, k = M33, l = M34;
        float m = M41, n = M42, o = M43, p = M44;

        // 2x2 minors of the bottom two rows
        float kp_lo = k * p - l * o;
        float jp_ln = j * p - l * n;
        float jo_kn = j * o - k * n;
        float ip_lm = i * p - l * m;
        float io_km = i * o - k * m;
        float in_jm = i * n - j * m;

        float a11 = (f * kp_lo - g * jp_ln + h * jo_kn);
        float a12 = -(e * kp_lo - g * ip_lm + h * io_km);
        float a13 = (e * jp_ln - f * ip_lm + h * in_jm);
        float a14 = -(e * jo_kn - f * io_km + g * in_jm);

        float det = a * a11 + b * a12 + c * a13 + d * a14;

        if(MathF.Abs(det) < float.Epsilon || !float.IsFinite(det)) {
            result = Identity;
            return false;
        }

        float invDet = 1.0f / det;

        // 2x2 minors of the top two rows (columns 3/4 combined with 2/1)
        float gp_ho = g * p - h * o;
        float fp_hn = f * p - h * n;
        float fo_gn = f * o - g * n;
        float ep_hm = e * p - h * m;
        float eo_gm = e * o - g * m;
        float en_fm = e * n - f * m;

        float gl_hk = g * l - h * k;
        float fl_hj = f * l - h * j;
        float fk_gj = f * k - g * j;
        float el_hi = e * l - h * i;
        float ek_gi = e * k - g * i;
        float ej_fi = e * j - f * i;

        result = new Mat4x4(
            a11 * invDet,
            -(b * kp_lo - c * jp_ln + d * jo_kn) * invDet,
             (b * gp_ho - c * fp_hn + d * fo_gn) * invDet,
            -(b * gl_hk - c * fl_hj + d * fk_gj) * invDet,

            a12 * invDet,
             (a * kp_lo - c * ip_lm + d * io_km) * invDet,
            -(a * gp_ho - c * ep_hm + d * eo_gm) * invDet,
             (a * gl_hk - c * el_hi + d * ek_gi) * invDet,

            a13 * invDet,
            -(a * jp_ln - b * ip_lm + d * in_jm) * invDet,
             (a * fp_hn - b * ep_hm + d * en_fm) * invDet,
            -(a * fl_hj - b * el_hi + d * ej_fi) * invDet,

            a14 * invDet,
             (a * jo_kn - b * io_km + c * in_jm) * invDet,
            -(a * fo_gn - b * eo_gm + c * en_fm) * invDet,
             (a * fk_gj - b * ek_gi + c * ej_fi) * invDet);

        return true;
    }

    public static Mat4x4 Add(Mat4x4 m1, Mat4x4 m2) {
        return m1.Add(m2);
    }

    public static Mat4x4 Sub(Mat4x4 m1, Mat4x4 m2) {
        return m1.Sub(m2);
    }

    public static Mat4x4 Mul(Mat4x4 m1, Mat4x4 m2) {
        return m1.Mul(m2);
    }

    public static Mat4x4 Mul(Mat4x4 m1, float s) {
        return m1.Mul(s);
    }

    public static Vec2f Mul(Mat4x4 m, Vec2f v) {
        return m.Mul(v);
    }

    public static Vec3f Mul(Mat4x4 m, Vec3f v) {
        return m.Mul(v);
    }

    public static Vec4f Mul(Mat4x4 m, Vec4f v) {
        return m.Mul(v);
    }

    public static bool Inv(Mat4x4 m, out Mat4x4 i) {
        return m.Inv(out i);
    }

    public static Mat4x4 operator +(Mat4x4 m1, Mat4x4 m2) {
        return Add(m1, m2);
    }

    public static Mat4x4 operator -(Mat4x4 m1, Mat4x4 m2) {
        return Sub(m1, m2);
    }

    public static Mat4x4 operator *(Mat4x4 m1, Mat4x4 m2) {
        return Mul(m1, m2);
    }

    public static Mat4x4 operator *(Mat4x4 m, float s) {
        return Mul(m, s);
    }

    public static Vec2f operator *(Mat4x4 m, Vec2f v) {
        return Mul(m, v);
    }

    public static Vec2f operator *(Vec2f v, Mat4x4 m) {
        return Mul(m, v);
    }

    public static Vec3f operator *(Mat4x4 m, Vec3f v) {
        return Mul(m, v);
    }

    public static Vec3f operator *(Vec3f v, Mat4x4 m) {
        return Mul(m, v);
    }

    public static Vec4f operator *(Mat4x4 m, Vec4f v) {
        return Mul(m, v);
    }

    public static Vec4f operator *(Vec4f v, Mat4x4 m) {
        return Mul(m, v);
    }

    public float[] ToArray() =>
        _m = _m ?? [M11, M12, M13, M14, M21, M22, M23, M24, M31, M32, M33, M34, M41, M42, M43, M44];
}

#pragma warning restore IDE0290
#pragma warning restore IDE0130
#pragma warning restore IDE0079