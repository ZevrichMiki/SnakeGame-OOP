using System;
using System.Drawing;
using System.Media;
using System.IO;
using System.Windows.Forms;

namespace OOPETRIS
{
    public class ShieldFood : GameEntity
    {
        public ShieldFood(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override void Draw(Graphics canvas, int width, int height)
        {
            // Sky blue shield
            Rectangle rect = new Rectangle(X * width, Y * height, width, height);
            canvas.FillEllipse(Brushes.SkyBlue, rect);

            // Optional glowing border
            using (Pen glow = new Pen(Color.White, 2))
            {
                canvas.DrawEllipse(glow, rect);
            }
        }

        public static void TryPlayShieldSound()
        {
            try
            {
                string soundPath = Path.Combine(
                    Application.StartupPath,
                    "Sounds",
                    "shield.wav"      // your special sound
                );

                if (File.Exists(soundPath))
                {
                    SoundPlayer sp = new SoundPlayer(soundPath);
                    sp.Play();
                }
            }
            catch
            {
                // ignore
            }
        }
    }
}
