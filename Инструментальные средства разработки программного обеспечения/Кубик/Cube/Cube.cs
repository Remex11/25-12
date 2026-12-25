using System.Numerics;

namespace CubeApp
{
    public class Cube
    {
        private const float Size = 2f;
        private const float Half = Size / 2;
        private const float StartHeight = 4f;
        private const float RotateSpeed = 2f;
        private const float Gravity = 9.8f;
        private const float Inertia = Size * Size / 6 + 3 * Half * Half;

        private static readonly Vector3[] vertices =
        {
            new Vector3(-Half, -Half, -Half),
            new Vector3(Half, -Half, -Half),
            new Vector3(Half, Half, -Half),
            new Vector3(-Half, Half, -Half),
            new Vector3(-Half, -Half, Half),
            new Vector3(Half, -Half, Half),
            new Vector3(Half, Half, Half),
            new Vector3(-Half, Half, Half)
        };

        private static readonly Vector3[] normals =
        {
            Vector3.UnitZ,
            -Vector3.UnitZ,
            Vector3.UnitX,
            -Vector3.UnitX,
            Vector3.UnitY,
            -Vector3.UnitY
        };

        public static readonly int[][] Faces =
        {
            new[] { 4, 5, 6, 7 },
            new[] { 1, 0, 3, 2 },
            new[] { 5, 1, 2, 6 },
            new[] { 0, 4, 7, 3 },
            new[] { 7, 6, 2, 3 },
            new[] { 0, 1, 5, 4 }
        };

        private float fallSpeed;
        private float tiltSpeed;
        private int pivot;
        private Vector3 pivotPoint;

        public Vector3 Position { get; private set; } = new Vector3(0, StartHeight, 0);
        public Quaternion Rotation { get; private set; } = Quaternion.CreateFromYawPitchRoll(0.6f, 0.4f, 0);
        public CubeState State { get; private set; } = CubeState.Hanging;
        public int BottomFace { get; private set; }

        public Vector3 GetVertex(int index)
        {
            return Position + Vector3.Transform(vertices[index], Rotation);
        }

        public Vector3 GetNormal(int face)
        {
            return Vector3.Transform(normals[face], Rotation);
        }

        public void Rotate(Vector3 axis, float time)
        {
            if (State == CubeState.Hanging)
            {
                Turn(axis, RotateSpeed * time);
            }
        }

        public void Drop()
        {
            if (State == CubeState.Hanging)
            {
                fallSpeed = 0;
                State = CubeState.Falling;
            }
        }

        public void Lift()
        {
            if (State == CubeState.Lying)
            {
                Position = new Vector3(0, StartHeight, 0);
                State = CubeState.Hanging;
            }
        }

        public void Update(float time)
        {
            if (State == CubeState.Falling)
            {
                Fall(time);
            }
            else if (State == CubeState.Tilting)
            {
                Tilt(time);
            }
        }

        private void Fall(float time)
        {
            fallSpeed += Gravity * time;
            Position -= new Vector3(0, fallSpeed * time, 0);

            int lowest = FindLowestVertex();
            float height = GetVertex(lowest).Y;

            if (height <= 0)
            {
                Position -= new Vector3(0, height, 0);
                pivot = lowest;
                pivotPoint = GetVertex(pivot);
                BottomFace = FindBottomFace();
                tiltSpeed = 0;
                State = CubeState.Tilting;
            }
        }

        private void Tilt(float time)
        {
            Vector3 normal = GetNormal(BottomFace);
            Vector3 axis = Vector3.Cross(normal, -Vector3.UnitY);
            float angle = MathF.Atan2(axis.Length(), -normal.Y);

            float dx = Position.X - pivotPoint.X;
            float dz = Position.Z - pivotPoint.Z;
            float distance = MathF.Max(MathF.Sqrt(dx * dx + dz * dz), 0.1f);

            tiltSpeed += Gravity * distance / Inertia * time;
            float step = tiltSpeed * time;

            if (step >= angle)
            {
                step = angle;
                State = CubeState.Lying;
            }

            if (angle > 0.0001f)
            {
                Turn(Vector3.Normalize(axis), step);
                Position = pivotPoint - Vector3.Transform(vertices[pivot], Rotation);
            }
        }

        private void Turn(Vector3 axis, float angle)
        {
            Quaternion turn = Quaternion.CreateFromAxisAngle(axis, angle);
            Rotation = Quaternion.Normalize(Quaternion.Concatenate(Rotation, turn));
        }

        private int FindLowestVertex()
        {
            int lowest = 0;

            for (int i = 1; i < vertices.Length; i++)
            {
                if (GetVertex(i).Y < GetVertex(lowest).Y)
                {
                    lowest = i;
                }
            }

            return lowest;
        }

        private int FindBottomFace()
        {
            int bottom = 0;

            for (int i = 1; i < normals.Length; i++)
            {
                if (GetNormal(i).Y < GetNormal(bottom).Y)
                {
                    bottom = i;
                }
            }

            return bottom;
        }
    }
}
