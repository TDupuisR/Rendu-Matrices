using System;

namespace Maths_Matrices.Tests
{
    public struct Vector3
    {
        public float x, y, z;

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static readonly Vector3 Zero = new Vector3(0,0,0);
        
        public Vector3(MatrixFloat matrix)
        {
            if (matrix.NbColumns != 1 || matrix.NbLines != 4)
                throw new ArgumentException("Matrix must be 4x1");

            this.x = matrix[0, 0];
            this.y = matrix[1, 0];
            this.z = matrix[2, 0];
        }


        public static Vector3 operator +(Vector3 a, Vector3 b)
        {
            return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
        }
        public static Vector3 operator -(Vector3 a, Vector3 b)
        {
            return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
        }
        public static Vector3 operator *(Vector3 v, float scalar)
        {
            return new Vector3(v.x * scalar, v.y * scalar, v.z * scalar);
        }
        public static Vector3 operator *(float scalar, Vector3 v)
        {
            return v * scalar;
        }
        public static Vector3 operator /(Vector3 v, float scalar)
        {
            return new Vector3(v.x / scalar, v.y / scalar, v.z / scalar);
        }
        public static Vector3 operator /(float scalar, Vector3 v)
        {
            return v / scalar;
        }


        public float Magnitude()
        {
            return (float)Math.Sqrt(x * x + y * y + z * z);
        }

        public Vector3 Normalized()
        {
            float magnitude = Magnitude();
            if (magnitude > 0f)
                return new Vector3(x / magnitude, y / magnitude, z / magnitude);
            return new Vector3(0f, 0f, 0f);
        }

        public static Vector3 Cross(Vector3 a, Vector3 b)
        {
            return new Vector3(
                a.y * b.z - a.z * b.y,
                a.z * b.x - a.x * b.z,
                a.x * b.y - a.y * b.x
            );
        }
    }
}