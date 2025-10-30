using OpenTK;
using OpenTK.Input;

namespace ConsoleApp4
{
    public class Camera
    {
        // Unde se afla camera 
        public Vector3 Position { get; set; }
        // Latimea si inaltimea ferestrei
        public float AspectRatio { get; set; }

        // Perspectiva camerei 
        private Vector3 _front = -Vector3.UnitZ;
        private Vector3 _up = Vector3.UnitY;
        private Vector3 _right = Vector3.UnitX;

        // Constructor ce creeaza camera cu o pozitie de start si un aspect ratio
        public Camera(Vector3 position, float aspectRatio)
        {
            Position = position;
            AspectRatio = aspectRatio;
        }

        // Se uita spre centru
        public Matrix4 GetViewMatrix()
        {
            return Matrix4.LookAt(Position, Vector3.Zero, Vector3.UnitY);
        }


        // Creeaza iluzia de profunzime 
        public Matrix4 GetProjectionMatrix()
        {
            return Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, AspectRatio, 1.0f, 250.0f);
        }

        // Se ocupa cu miscarea camerei 
        public void Update(float frameTime)
        {
            KeyboardState input = Keyboard.GetState();
            float cameraSpeed = 5.0f * frameTime;

            if (input.IsKeyDown(Key.W)) Position += _front * cameraSpeed;
            if (input.IsKeyDown(Key.S)) Position -= _front * cameraSpeed;
            if (input.IsKeyDown(Key.A)) Position -= _right * cameraSpeed;
            if (input.IsKeyDown(Key.D)) Position += _right * cameraSpeed;
            if (input.IsKeyDown(Key.Q)) Position += _up * cameraSpeed;
            if (input.IsKeyDown(Key.E)) Position -= _up * cameraSpeed;
        }
    }
}