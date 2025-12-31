using Maths_Matrices.Tests;
using System;

public class Quaternion
{
    public float x, y, z, w;

    public Quaternion(float x, float y, float z, float w)
    {
        this.x = x;
        this.y = y;
        this.z = z;
        this.w = w;
    }

    public Quaternion(Quaternion other)
    {
        x = other.x; y = other.y; z = other.z; w = other.w;
    }

    public static Quaternion Identity => new Quaternion(0f, 0f, 0f, 1f);

    public static Quaternion AngleAxis(float angleDeg, Vector3 axis)
    {
        double rad = angleDeg * Math.PI / 180.0;
        axis = axis.Normalized();
        float s = (float)Math.Sin(rad / 2.0);
        float c = (float)Math.Cos(rad / 2.0);
        return new Quaternion(axis.x * s, axis.y * s, axis.z * s, c);
    }

    public static Quaternion Euler(float xDeg, float yDeg, float zDeg)
    {
        Quaternion qX = AngleAxis(xDeg, new Vector3(1f, 0f, 0f));
        Quaternion qY = AngleAxis(yDeg, new Vector3(0f, 1f, 0f));
        Quaternion qZ = AngleAxis(zDeg, new Vector3(0f, 0f, 1f));
        return qY * qX * qZ; // Order: RY * RX * RZ
    }

    public Vector3 EulerAngles
    {
        get
        {
            // Convert Quaternion -> EulerAngles (XYZ)
            float ysqr = y * y;

            float t0 = +2.0f * (w * x + y * z);
            float t1 = +1.0f - 2.0f * (x * x + ysqr);
            float X = (float)(Math.Atan2(t0, t1) * 180.0 / Math.PI);

            float t2 = +2.0f * (w * y - z * x);
            t2 = t2 > 1f ? 1f : t2;
            t2 = t2 < -1f ? -1f : t2;
            float Y = (float)(Math.Asin(t2) * 180.0 / Math.PI);

            float t3 = +2.0f * (w * z + x * y);
            float t4 = +1.0f - 2.0f * (ysqr + z * z);
            float Z = (float)(Math.Atan2(t3, t4) * 180.0 / Math.PI);

            return new Vector3(X, Y, Z);
        }
    }

    public static Quaternion operator *(Quaternion a, Quaternion b)
    {
        return new Quaternion(
            a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y,
            a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x,
            a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w,
            a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z
        );
    }

    public static Vector3 operator *(Quaternion q, Vector3 v)
    {
        // Rotate vector by quaternion
        Vector3 qVec = new Vector3(q.x, q.y, q.z);
        Vector3 t = 2 * Vector3.Cross(qVec, v);
        return v + q.w * t + Vector3.Cross(qVec, t);
    }

    public MatrixFloat Matrix
    {
        get
        {
            float xx = x * x, yy = y * y, zz = z * z;
            float xy = x * y, xz = x * z, yz = y * z;
            float wx = w * x, wy = w * y, wz = w * z;

            return new MatrixFloat(new float[,]
            {
                {1 - 2*(yy+zz), 2*(xy-wz), 2*(xz+wy), 0f},
                {2*(xy+wz), 1 - 2*(xx+zz), 2*(yz-wx), 0f},
                {2*(xz-wy), 2*(yz+wx), 1 - 2*(xx+yy), 0f},
                {0f, 0f, 0f, 1f}
            });
        }
    }
}
