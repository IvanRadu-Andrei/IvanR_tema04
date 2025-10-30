using OpenTK;
using System;
using System.Drawing;

namespace ConsoleApp4
{
    class Randomizer
    {
        private Random r;

        public Randomizer()
        {
            r = new Random();
        }

        // Funcția genereaza o culoare, fiind folosita în Window3D pentru a da fiecarui cub o culoare diferita
        public Color GenerateColor()
        {
            int genR = r.Next(0, 256);
            int genG = r.Next(0, 256);
            int genB = r.Next(0, 256);
            return Color.FromArgb(genR, genG, genB);
        }

        // Functia genereaza un int , fiind folosita in Window3D pentru a stabili unde apar cuburile ( coordonatele cuburilor ) 
        public int GeneratePositiveInt(int limit)
        {
            return r.Next(0, limit);
        }



        // Functia genereaza un float , fiind folosita in Window3D pentru a putea da fiecarui cub o marime diferita
        public float GenerateFloat(float min, float max)
        {
            return (float)(r.NextDouble() * (max - min) + min);
        }
    }
}