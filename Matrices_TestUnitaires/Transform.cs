using Maths_Matrices.Tests;
using System;

public class Transform
{
    private Vector3 _localPosition = new Vector3(0f, 0f, 0f);
    private Vector3 _localRotation = new Vector3(0f, 0f, 0f); // Euler angles en degrés
    private Vector3 _localScale = new Vector3(1f, 1f, 1f);

    private Transform _parent = null;

    public Vector3 LocalPosition
    {
        get => _localPosition;
        set
        {
            _localPosition = value;
            UpdateMatrices();
        }
    }

    public Vector3 LocalRotation
    {
        get => _localRotation;
        set
        {
            _localRotation = value;
            _localRotationQuaternion = Quaternion.Euler(value.x, value.y, value.z);
        }
    }

    public Vector3 LocalScale
    {
        get => _localScale;
        set
        {
            _localScale = value;
            UpdateMatrices();
        }
    }

    public Transform Parent => _parent;

    public void SetParent(Transform parent)
    {
        _parent = parent;
        UpdateMatrices();
    }

    public Vector3 WorldPosition
    {
        get
        {
            var m = LocalToWorldMatrix;
            return new Vector3(m[0, 3], m[1, 3], m[2, 3]);
        }
        set
        {
            if (_parent == null)
            {
                LocalPosition = value;
            }
            else
            {
                // LocalPosition = inverse(parent.LocalToWorldMatrix) * worldPos
                MatrixFloat parentInverse = _parent.LocalToWorldMatrix.InvertByRowReduction();
                Vector4 world = new Vector4(value.x, value.y, value.z, 1f);
                Vector4 local = parentInverse * world;
                LocalPosition = new Vector3(local.x, local.y, local.z);
            }
        }
    }

    private Quaternion _localRotationQuaternion = Quaternion.Identity;

    public Quaternion LocalRotationQuaternion
    {
        get => _localRotationQuaternion;
        set
        {
            _localRotationQuaternion = value;
            _localRotation = value.EulerAngles;
        }
    }

    public MatrixFloat LocalRotationXMatrix
    {
        get
        {
            float rad = DegreesToRadians(_localRotation.x);
            float cos = (float)Math.Cos(rad);
            float sin = (float)Math.Sin(rad);
            return new MatrixFloat(new float[,]
            {
                    {1f, 0f, 0f, 0f},
                    {0f, cos, -sin, 0f},
                    {0f, sin, cos, 0f},
                    {0f, 0f, 0f, 1f}
            });
        }
    }

    public MatrixFloat LocalRotationYMatrix
    {
        get
        {
            float rad = DegreesToRadians(_localRotation.y);
            float cos = (float)Math.Cos(rad);
            float sin = (float)Math.Sin(rad);
            return new MatrixFloat(new float[,]
            {
                    {cos, 0f, sin, 0f},
                    {0f, 1f, 0f, 0f},
                    {-sin, 0f, cos, 0f},
                    {0f, 0f, 0f, 1f}
            });
        }
    }

    public MatrixFloat LocalRotationZMatrix
    {
        get
        {
            float rad = DegreesToRadians(_localRotation.z);
            float cos = (float)Math.Cos(rad);
            float sin = (float)Math.Sin(rad);
            return new MatrixFloat(new float[,]
            {
                    {cos, -sin, 0f, 0f},
                    {sin, cos, 0f, 0f},
                    {0f, 0f, 1f, 0f},
                    {0f, 0f, 0f, 1f}
            });
        }
    }

    public MatrixFloat LocalRotationMatrix
    {
        get
        {
            // Rotation order: X * Y * Z
            return LocalRotationXMatrix * LocalRotationYMatrix * LocalRotationZMatrix;
        }
    }

    private float DegreesToRadians(float degrees)
    {
        return degrees * (float)Math.PI / 180f;
    }

    // Matrices de base
    public MatrixFloat LocalTranslationMatrix { get; private set; } = MatrixFloat.Identity(4);
    public MatrixFloat LocalScaleMatrix { get; private set; } = MatrixFloat.Identity(4);
    public MatrixFloat LocalToWorldMatrix { get; private set; } = MatrixFloat.Identity(4);
    public MatrixFloat WorldToLocalMatrix { get; private set; } = MatrixFloat.Identity(4);

    private void UpdateMatrices()
    {
        // Translation
        LocalTranslationMatrix = new MatrixFloat(new[,]
        {
            {1f,0f,0f,LocalPosition.x},
            {0f,1f,0f,LocalPosition.y},
            {0f,0f,1f,LocalPosition.z},
            {0f,0f,0f,1f}
        });

        // Rotation (degrees to radians)
        float rx = LocalRotation.x * (float)Math.PI / 180f;
        float ry = LocalRotation.y * (float)Math.PI / 180f;
        float rz = LocalRotation.z * (float)Math.PI / 180f;

        float cosX = (float)Math.Cos(rx), sinX = (float)Math.Sin(rx);
        float cosY = (float)Math.Cos(ry), sinY = (float)Math.Sin(ry);
        float cosZ = (float)Math.Cos(rz), sinZ = (float)Math.Sin(rz);

        // Scale
        LocalScaleMatrix = new MatrixFloat(new[,]
        {
            {LocalScale.x,0f,0f,0f},
            {0f,LocalScale.y,0f,0f},
            {0f,0f,LocalScale.z,0f},
            {0f,0f,0f,1f}
        });

        // LocalToWorld = ParentMatrix * (T * R * S)
        MatrixFloat localMatrix = LocalTranslationMatrix * LocalRotationMatrix * LocalScaleMatrix;
        if (_parent != null)
            LocalToWorldMatrix = _parent.LocalToWorldMatrix * localMatrix;
        else
            LocalToWorldMatrix = localMatrix;

        // WorldToLocal = inverse(LocalToWorld)
        WorldToLocalMatrix = LocalToWorldMatrix.InvertByRowReduction();
    }
}