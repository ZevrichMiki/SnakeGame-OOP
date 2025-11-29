using System;
using System.Drawing;
using System.Media;
using System.IO;
using System.Windows.Forms;

namespace OOPETRIS
{
    public class PoisonFood : GameEntity
    {
        public PoisonFood(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override void Draw(Graphics canvas, int width, int height)
        {
            Rectangle rect = new Rectangle(X * width, Y * height, width, height);

            // Dark green poison berry
            using (SolidBrush b = new SolidBrush(Color.FromArgb(40, 120, 40)))
                canvas.FillEllipse(b, rect);

            using (Pen border = new Pen(Color.LimeGreen, 2))
                canvas.DrawEllipse(border, rect);
        }

        public static void PlayPoisonSound()
        {
            try
            {
                string soundPath = Path.Combine(
                    Application.StartupPath,
                    "Sounds",
                    "poison.wav"
                );

                if (File.Exists(soundPath))
                {
                    SoundPlayer sp = new SoundPlayer(soundPath);
                    sp.Play();
                }
            }
            catch { }
        }
    }
}
