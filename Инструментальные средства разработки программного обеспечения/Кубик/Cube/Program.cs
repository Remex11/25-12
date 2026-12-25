using System.Numerics;
using Raylib_cs;

namespace CubeApp
{
    public class Program
    {
        private static readonly Color[] colors =
        {
            Color.Red,
            Color.Orange,
            Color.Blue,
            Color.Green,
            Color.Yellow,
            Color.RayWhite
        };

        private static readonly string[] names =
        {
            "красная",
            "оранжевая",
            "синяя",
            "зелёная",
            "жёлтая",
            "белая"
        };

        private static Cube cube = new Cube();
        private static Font font;

        public static void Main()
        {
            Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
            Raylib.InitWindow(1000, 700, "Кубик");
            Raylib.SetTargetFPS(60);
            font = LoadFont();

            Camera3D camera = new Camera3D();
            camera.Position = new Vector3(6, 6, 10);
            camera.Target = new Vector3(0, 2, 0);
            camera.Up = Vector3.UnitY;
            camera.FovY = 45;
            camera.Projection = CameraProjection.Perspective;

            while (!Raylib.WindowShouldClose())
            {
                float time = MathF.Min(Raylib.GetFrameTime(), 0.05f);
                CheckKeys(time);
                cube.Update(time);

                Raylib.BeginDrawing();
                Raylib.ClearBackground(new Color(225, 232, 238, 255));

                Raylib.BeginMode3D(camera);
                Raylib.DrawPlane(Vector3.Zero, new Vector2(16, 16), new Color(170, 178, 186, 255));
                DrawShadow();
                DrawCube();
                Raylib.EndMode3D();

                DrawHelp();
                Raylib.EndDrawing();
            }

            Raylib.UnloadFont(font);
            Raylib.CloseWindow();
        }

        private static void CheckKeys(float time)
        {
            bool shift = Raylib.IsKeyDown(KeyboardKey.LeftShift) || Raylib.IsKeyDown(KeyboardKey.RightShift);

            if (Raylib.IsKeyDown(KeyboardKey.Up)) cube.Rotate(-Vector3.UnitX, time);
            if (Raylib.IsKeyDown(KeyboardKey.Down)) cube.Rotate(Vector3.UnitX, time);
            if (Raylib.IsKeyDown(KeyboardKey.Left)) cube.Rotate(shift ? Vector3.UnitZ : -Vector3.UnitY, time);
            if (Raylib.IsKeyDown(KeyboardKey.Right)) cube.Rotate(shift ? -Vector3.UnitZ : Vector3.UnitY, time);

            if (Raylib.IsKeyPressed(KeyboardKey.Space))
            {
                if (cube.State == CubeState.Lying)
                {
                    cube.Lift();
                }
                else
                {
                    cube.Drop();
                }
            }
        }

        private static void DrawCube()
        {
            for (int i = 0; i < Cube.Faces.Length; i++)
            {
                Vector3[] points = GetPoints(i);
                Raylib.DrawTriangle3D(points[0], points[1], points[2], colors[i]);
                Raylib.DrawTriangle3D(points[0], points[2], points[3], colors[i]);

                for (int j = 0; j < 4; j++)
                {
                    Raylib.DrawCylinderEx(points[j], points[(j + 1) % 4], 0.02f, 0.02f, 8, Color.Black);
                }
            }
        }

        private static void DrawShadow()
        {
            Rlgl.DrawRenderBatchActive();
            Rlgl.DisableBackfaceCulling();

            for (int i = 0; i < Cube.Faces.Length; i++)
            {
                Vector3[] points = GetPoints(i);

                for (int j = 0; j < 4; j++)
                {
                    points[j].Y = 0.01f;
                }

                Raylib.DrawTriangle3D(points[0], points[1], points[2], Color.Gray);
                Raylib.DrawTriangle3D(points[0], points[2], points[3], Color.Gray);
            }

            Rlgl.DrawRenderBatchActive();
            Rlgl.EnableBackfaceCulling();
        }

        private static Vector3[] GetPoints(int face)
        {
            Vector3[] points = new Vector3[4];

            for (int i = 0; i < 4; i++)
            {
                points[i] = cube.GetVertex(Cube.Faces[face][i]);
            }

            return points;
        }

        private static void DrawHelp()
        {
            DrawLine("Вверх / вниз - поворот по оси X", 20);
            DrawLine("Влево / вправо - поворот по оси Y", 48);
            DrawLine("Shift + влево / вправо - поворот по оси Z", 76);
            DrawLine(cube.State == CubeState.Lying ? "Пробел - поднять кубик" : "Пробел - бросить кубик", 104);

            if (cube.State == CubeState.Lying)
            {
                DrawLine("Кубик лёг на грань: " + names[cube.BottomFace], 650);
            }
        }

        private static void DrawLine(string text, int y)
        {
            Raylib.DrawTextEx(font, text, new Vector2(20, y), 24, 0, Color.Black);
        }

        private static Font LoadFont()
        {
            List<int> symbols = new List<int>();

            for (int i = 32; i < 127; i++) symbols.Add(i);
            for (int i = 1025; i < 1106; i++) symbols.Add(i);

            return Raylib.LoadFontEx("C:/Windows/Fonts/arial.ttf", 24, symbols.ToArray(), symbols.Count);
        }
    }
}
