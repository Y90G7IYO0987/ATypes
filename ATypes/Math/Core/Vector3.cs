using System;

namespace ATypes.Math
{
    public struct Vector3
    {
        public float x => _x;
        public float y => _y;
        public float z => _z;

        private readonly float _x;
        private readonly float _y;
        private readonly float _z;

        public static readonly Vector3 Zero = new Vector3(0, 0, 0);
        public static readonly Vector3 One = new Vector3(1, 1, 1);

        public float Magnitude
        {
            get { return Calculus.Sqrt(_x * _x + _y * _y + _z * _z, 2); }
        }

        public float SqrMagnitude
        {
            get { return _x * _x + _y * _y + _z * _z; }
        }

        public Vector3(float x, float y, float z)
        {
            _x = x;
            _y = y;
            _z = z;
        }

        public static float Distance(Vector3 v1, Vector3 v2)
        {
            float dx = (v1._x - v2._x);
            float dy = (v1._y - v2._y);
            float dz = (v1._z - v2._z);

            return Calculus.Sqrt(dx * dx + dy * dy + dz * dz, 2);
        }

        public Vector3 Normalize()
        {
            var length = Magnitude;

            if (length == 0)
                return Zero;

            return new Vector3(_x / length, _y / length, _z / length);
        }

        public override bool Equals(Object obj)
        {
            if (obj is not Vector3 other)
                return false;

            return _x == other._x && _y == other._y && _z == other._z;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_x, _y, _z);
        }

        public static Boolean operator ==(Vector3 v1, Vector3 v2) => v1.Equals(v2);

        public static Boolean operator !=(Vector3 v1, Vector3 v2) => !v1.Equals(v2);

        public static Vector3 operator +(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1._x + v2._x, v1._y + v2._y, v1._z + v2._z);
        }

        public static Vector3 operator -(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1._x - v2._x, v1._y - v2._y, v1._z - v2._z);
        }

        public static Vector3 operator *(Vector3 vector, float scalar)
        {
            return new Vector3(vector._x * scalar, vector._y * scalar, vector._z * scalar);
        }

        public static Vector3 operator /(Vector3 vector, float scalar)
        {
            if (scalar == 0)
                return Zero;

            return new Vector3(vector._x / scalar, vector._y / scalar, vector._z / scalar);
        }

        public static implicit operator Vector3(float[] arr)
        {
            return new Vector3(arr[0], arr[1], arr[2]);
        }

        public static implicit operator float[](Vector3 vector)
        {
            return new float[] { vector._x, vector._y, vector._z };
        }
    }
}
