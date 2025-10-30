using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Drawing;

namespace ConsoleApp4
{
    public class Cube
    {
        // Fiecare cub  are Position, Velocity, Color, halfSize.
        // Position pentur pozitionare
        // Velocity pentu viteza
        // Color pentru culoare
        // halfSize - jumatate din latimea sa

        public Vector3 Position;
        public Vector3 Velocity;
        public Color Color;
        private float halfSize;


        // Constructor pentru crearea cuburilor, cu o pozitie de start, o culoare si marime 
        public Cube(Vector3 position, Color color, float size)
        {
            this.Position = position;
            this.Color = color;
            this.Velocity = Vector3.Zero;
            this.halfSize = size / 2.0f;
        }

        // Functie ce se executa la fiecare cadru, facand obiectul sa cada tot mai repede si verifica daca a atins pamantul
        public void Update(float deltaTime, Vector3 gravity)
        {
            Velocity += gravity * deltaTime;
            Position += Velocity * deltaTime;

            if (Position.Y < halfSize)
            {
                Position.Y = halfSize;
                Velocity.Y = 0;
            }
        }   

        // Functie ce se ocupa de desenarea pe ecran a cubului
        public void Draw()
        {
            GL.PushMatrix();
            GL.Translate(Position);
            GL.Begin(PrimitiveType.Quads);
            GL.Color3(Color);


            // Fata de jos
            GL.Vertex3(-halfSize, -halfSize, -halfSize);
            GL.Vertex3(halfSize, -halfSize, -halfSize);
            GL.Vertex3(halfSize, -halfSize, halfSize);
            GL.Vertex3(-halfSize, -halfSize, halfSize);


            // Fata de sus
            GL.Vertex3(-halfSize, halfSize, -halfSize);
            GL.Vertex3(halfSize, halfSize, -halfSize);
            GL.Vertex3(halfSize, halfSize, halfSize);
            GL.Vertex3(-halfSize, halfSize, halfSize);

            // Fata din spate
            GL.Vertex3(-halfSize, -halfSize, -halfSize);
            GL.Vertex3(halfSize, -halfSize, -halfSize);
            GL.Vertex3(halfSize, halfSize, -halfSize);
            GL.Vertex3(-halfSize, halfSize, -halfSize);
            
            // Fata din fata
            GL.Vertex3(-halfSize, -halfSize, halfSize);
            GL.Vertex3(halfSize, -halfSize, halfSize);
            GL.Vertex3(halfSize, halfSize, halfSize);
            GL.Vertex3(-halfSize, halfSize, halfSize);

            // Fata din stanga
            GL.Vertex3(-halfSize, -halfSize, -halfSize);
            GL.Vertex3(-halfSize, -halfSize, halfSize);
            GL.Vertex3(-halfSize, halfSize, halfSize);
            GL.Vertex3(-halfSize, halfSize, -halfSize);

            // Fata din dreapta 
            GL.Vertex3(halfSize, -halfSize, -halfSize);
            GL.Vertex3(halfSize, -halfSize, halfSize);
            GL.Vertex3(halfSize, halfSize, halfSize);
            GL.Vertex3(halfSize, halfSize, -halfSize);

            GL.End();
            GL.PopMatrix();
        }
    }
}