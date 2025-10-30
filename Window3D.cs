using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System;
using System.Drawing;
using System.Collections.Generic;

namespace ConsoleApp4
{
    class Window3D : GameWindow
    {

        // Ce taste si butoane au fost apasate la momentul anterior
        private KeyboardState previousKeyboard;
        private MouseState previousMouse;

        // Pentru a genera valori aleatorii
        private Randomizer rando;

        // Lista cu cuburile prezente in scena
        private List<Cube> cubes = new List<Cube>();
        private Camera camera;

        private bool showAxes = true;
        private bool showGrid = true;
        private Vector3 gravity = new Vector3(0, -9.81f, 0);

        private Color DEFAULT_BACK_COLOR = Color.FromArgb(25, 25, 35);

        // Se stabileste marimea ferestrei , titlul si se pregateste rando
        public Window3D() : base(1280, 768, new GraphicsMode(32, 24, 0, 8), "Simulare Cuburi")
        {
            VSync = VSyncMode.On;
            rando = new Randomizer();
        }

        // Executarea doar la load, activeaza depthtest pentru ca obiectele din fata sa le acopere pe cele din spate,  afiseaza meniul de ajutor 
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Hint(HintTarget.PolygonSmoothHint, HintMode.Nicest);

            camera = new Camera(new Vector3(15, 10, 20), (float)this.Width / this.Height);

            DisplayHelp();
        }

        // Executat la resize window
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            GL.ClearColor(DEFAULT_BACK_COLOR);
            GL.Viewport(0, 0, this.Width, this.Height);

            Matrix4 perspectiva = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, (float)this.Width / (float)this.Height, 1, 250);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspectiva);

            if (camera != null)
            {
                camera.AspectRatio = (float)this.Width / this.Height;
            }
        }

        // La fiecare frame se verifica tastele si butoanele apasate, executa actiunile specifice, misca camera, genereaza cuburi, aplica fizica.
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            KeyboardState currentKeyboard = Keyboard.GetState();
            MouseState currentMouse = Mouse.GetState();

            if (currentKeyboard[Key.Escape])
            {
                Exit();
            }

            if (currentKeyboard[Key.H] && !previousKeyboard[Key.H])
            {
                DisplayHelp();
            }

            if (currentKeyboard[Key.R] && !previousKeyboard[Key.R])
            {
                cubes.Clear();
                GL.ClearColor(DEFAULT_BACK_COLOR);
                gravity = new Vector3(0, -9.81f, 0);
            }

            if (currentKeyboard[Key.B] && !previousKeyboard[Key.B])
            {
                GL.ClearColor(rando.GenerateColor());
            }

            if (currentKeyboard[Key.K] && !previousKeyboard[Key.K])
            {
                showAxes = !showAxes;
            }

            if (currentKeyboard[Key.V] && !previousKeyboard[Key.V])
            {
                showGrid = !showGrid;
            }

            if (currentKeyboard[Key.G] && !previousKeyboard[Key.G])
            {
                if (gravity.Y != 0)
                {
                    gravity.Y = -3f;
                }
                else
                {
                    gravity.Y = -9.81f;
                }
            }

            camera.Update((float)e.Time);

            if (currentMouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released)
            {
                float x = rando.GeneratePositiveInt(10);
                float y = rando.GeneratePositiveInt(10) + 15;
                float z = rando.GeneratePositiveInt(10);
                float size = rando.GenerateFloat(0.5f,1.5f);

                cubes.Add(new Cube(new Vector3(x, y, z), rando.GenerateColor(), size));
            }

            if (currentMouse.RightButton == ButtonState.Pressed && previousMouse.RightButton == ButtonState.Released)
            {
                cubes.Clear();
            }

            foreach (var cube in cubes)
            {
                cube.Update((float)e.Time, gravity);
            }

            previousKeyboard = currentKeyboard;
            previousMouse = currentMouse;
        }

        // Scopul este desenarea pe ecran a starii actuale
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            Matrix4 viewMatrix = camera.GetViewMatrix();
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref viewMatrix);

            DrawAxesAndGrid();

            foreach (var cube in cubes)
            {
                cube.Draw();
            }

            SwapBuffers();
        }


        // Functie pentru generarea de axes si grid 
        private void DrawAxesAndGrid()
        {
            GL.LineWidth(2.0f);
            GL.Begin(PrimitiveType.Lines);

            if (showAxes)
            {
                GL.Color3(Color.Red);
                GL.Vertex3(0, 0, 0); GL.Vertex3(100, 0.1, 0);
                GL.Color3(Color.Green);
                GL.Vertex3(0, 0, 0); GL.Vertex3(0, 100, 0);
                GL.Color3(Color.Blue);
                GL.Vertex3(0, 0, 0); GL.Vertex3(0, 0.1, 100);
            }

            if (showGrid)
            {
                GL.Color3(Color.Gray);
                for (int i = -20; i <= 20; i++)
                {
                    GL.Vertex3(-20, 0, i); GL.Vertex3(20, 0, i);
                    GL.Vertex3(i, 0, -20); GL.Vertex3(i, 0, 20);
                }
            }
            GL.End();
            GL.LineWidth(1.0f);
        }

        // Functie pentru afisarea textului meniului
        private void DisplayHelp()
        {
            Console.Clear();
            Console.WriteLine("\n     MENIU");
            Console.WriteLine(" (H) - meniu");
            Console.WriteLine(" (ESC) - parasire aplicatie");
            Console.WriteLine(" (K) - schimbare vizibilitate sistem de axe");
            Console.WriteLine(" (R) - reseteaza scena");
            Console.WriteLine(" (B) - schimbare culoare de fundal");
            Console.WriteLine(" (V) - schimbare vizibilitate grid");
            Console.WriteLine(" (W,A,S,D,Q,E) - deplasare camera");
            Console.WriteLine(" (G) - manipuleaza gravitatia");
            Console.WriteLine(" (Mouse clic stanga) - genereaza un nou obiect");
            Console.WriteLine(" (Mouse clic dreapta) - curata lista de obiecte");
        }
    }
}