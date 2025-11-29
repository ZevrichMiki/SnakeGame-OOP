using System;
using System.Drawing;
using System.Media;
using System.IO;
using System.Windows.Forms;

namespace OOPETRIS
{
    public class SlowFood : GameEntity
    {
        public SlowFood(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override void Draw(Graphics canvas, int width, int height)
        {
            // Purple berry
            Rectangle rect = new Rectangle(X * width, Y * height, width, height);
            canvas.FillEllipse(Brushes.MediumPurple, rect);

            // Optional border
            using (Pen p = new Pen(Color.White, 2))
            {
                canvas.DrawEllipse(p, rect);
            }
        }

        public static void PlaySlowSound()
        {
            try
            {
                string soundPath = Path.Combine(
                    Application.StartupPath,
                    "Sounds",
                    "slow.wav"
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

