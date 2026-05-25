using System;

namespace NeonHarbor.Gameplay.Shared
{
    public struct Vector3f
    {
        public static readonly Vector3f Zero = new Vector3f(0.0f, 0.0f, 0.0f);
        public static readonly Vector3f Forward = new Vector3f(0.0f, 0.0f, 1.0f);

        public Vector3f(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public float X { get; }
        public float Y { get; }
        public float Z { get; }

        public float Magnitude
        {
            get { return (float)Math.Sqrt(X * X + Y * Y + Z * Z); }
        }

        public Vector3f Normalized
        {
            get
            {
                float magnitude = Magnitude;
                return magnitude <= 0.0f ? Zero : this / magnitude;
            }
        }

        public static Vector3f FromYaw(float yawDegrees)
        {
            float radians = yawDegrees * (float)Math.PI / 180.0f;
            return new Vector3f((float)Math.Sin(radians), 0.0f, (float)Math.Cos(radians));
        }

        public static float Dot(Vector3f left, Vector3f right)
        {
            return left.X * right.X + left.Y * right.Y + left.Z * right.Z;
        }

        public static Vector3f operator +(Vector3f left, Vector3f right)
        {
            return new Vector3f(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
        }

        public static Vector3f operator -(Vector3f left, Vector3f right)
        {
            return new Vector3f(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
        }

        public static Vector3f operator *(Vector3f value, float scalar)
        {
            return new Vector3f(value.X * scalar, value.Y * scalar, value.Z * scalar);
        }

        public static Vector3f operator /(Vector3f value, float scalar)
        {
            return new Vector3f(value.X / scalar, value.Y / scalar, value.Z / scalar);
        }
    }
}
