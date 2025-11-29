using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Media;
using System.IO;
using System.Windows.Forms;

namespace OOPETRIS
{
    public class ExplodingFood : GameEntity
    {
        public ExplodingFood(int x, int y)
        {
            X = x;
            Y = y;
        }

        // Draw as a darker red with an 'X' so it's obvious it's dangerous
        public override void Draw(Graphics canvas, int width, int height)
        {
            if (!GlobalVisibility) return;   // skip drawing (blink)

            Rectangle rect = new Rectangle(X * width, Y * height, width, height);

            canvas.FillEllipse(Brushes.OrangeRed, rect);

            Rectangle inner = new Rectangle(rect.X + width / 6,
                                            rect.Y + height / 6,
                                            width * 2 / 3,
                                            height * 2 / 3);

            canvas.FillEllipse(Brushes.DarkRed, inner);

            using (Pen p = new Pen(Brushes.Black, 2))
            {
                canvas.DrawLine(p, rect.Left + 3, rect.Top + 3, rect.Right - 3, rect.Bottom - 3);
                canvas.DrawLine(p, rect.Right - 3, rect.Top + 3, rect.Left + 3, rect.Bottom - 3);
            }
        }

        public static bool GlobalVisibility = true;

        // optional helper to attempt to play an explosion effect
        public static void TryPlayExplosionSound()
        {
            try
            {
                string soundPath = Path.Combine(
                    Application.StartupPath,
                    "Sounds",
                    "pixel-explosion-319166.wav"
                );

                if (File.Exists(soundPath))
                {
                    SoundPlayer sp = new SoundPlayer(soundPath);
                    sp.Play();
                }
            }
            catch
            {
                // ignore errors (no file, etc.)
            }
        }
        

    }
}
