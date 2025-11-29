using System;
using System.Drawing;
using System.Media;
using System.IO;
using System.Windows.Forms;

namespace OOPETRIS
{
    public class GoldenFood : GameEntity
    {
        public GoldenFood(int x, int y) { X = x; Y = y; }

        public override void Draw(Graphics canvas, int width, int height)
        {
            Rectangle r = new Rectangle(X * width, Y * height, width, height);
            using (Brush gold = new SolidBrush(Color.Gold))
                canvas.FillEllipse(gold, r);
            using (Pen glow = new Pen(Color.Orange, 3))
                canvas.DrawEllipse(glow, r);
        }

        public static void TryPlayGoldenSound()
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "Sounds", "golden.wav");
                if (File.Exists(path)) { var sp = new SoundPlayer(path); sp.Play(); }
            }
            catch { }
        }
    }
}

