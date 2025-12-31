using System;

namespace Maths_Matrices.Tests
{
    public struct Vector4
    {
        public float x, y, z, w;

        public Vector4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static readonly Vector4 Zero = new Vector4(0f, 0f, 0f, 0f);

        public Vector4(MatrixFloat matrix)
        {
            if (matrix.NbColumns != 1 || matrix.NbLines != 4)
                throw new ArgumentException("Matrix must be 4x1");

            this.x = matrix[0, 0];
            this.y = matrix[1, 0];
            this.z = matrix[2, 0];
            this.w = matrix[3, 0];
        }

        // Addition et soustraction
        public static Vector4 operator +(Vector4 a, Vector4 b)
        {
            return new Vector4(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
        }

        public static Vector4 operator -(Vector4 a, Vector4 b)
        {
            return new Vector4(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);
        }

        // Multiplication et division par un scalaire
        public static Vector4 operator *(Vector4 v, float scalar)
        {
            return new Vector4(v.x * scalar, v.y * scalar, v.z * scalar, v.w * scalar);
        }

        public static Vector4 operator *(float scalar, Vector4 v)
        {
            return v * scalar;
        }

        public static Vector4 operator /(Vector4 v, float scalar)
        {
            return new Vector4(v.x / scalar, v.y / scalar, v.z / scalar, v.w / scalar);
        }

        public static Vector4 operator /(float scalar, Vector4 v)
        {
            return v / scalar;
        }

        public static Vector4 operator *(MatrixFloat m, Vector4 v)
        {
            if (m.NbLines != 4 || m.NbColumns != 4)
                throw new ArgumentException("Matrix must be 4x4 to multiply with Vector4");

            return new Vector4(
                m[0, 0] * v.x + m[0, 1] * v.y + m[0, 2] * v.z + m[0, 3] * v.w,
                m[1, 0] * v.x + m[1, 1] * v.y + m[1, 2] * v.z + m[1, 3] * v.w,
                m[2, 0] * v.x + m[2, 1] * v.y + m[2, 2] * v.z + m[2, 3] * v.w,
                m[3, 0] * v.x + m[3, 1] * v.y + m[3, 2] * v.z + m[3, 3] * v.w
            );
        }

        // Magnitude et normalisation
        public float Magnitude()
        {
            return (float)Math.Sqrt(x * x + y * y + z * z + w * w);
        }

        public Vector4 Normalized()
        {
            float magnitude = Magnitude();
            if (magnitude > 0f)
                return new Vector4(x / magnitude, y / magnitude, z / magnitude, w / magnitude);
            return Vector4.Zero;
        }
    }
}