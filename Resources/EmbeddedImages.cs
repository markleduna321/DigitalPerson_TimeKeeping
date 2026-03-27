using System.Drawing;
using System.Drawing.Drawing2D;

namespace BiometricApp.Resources
{
    internal static class EmbeddedImages
    {
        public static Image GetMatchImage()
        {
            // Try to load embedded PNG resource first (Assembly resource name: BiometricApp.Assets.finger_match.png)
            try
            {
                var asm = typeof(EmbeddedImages).Assembly;
                var resName = "BiometricApp.Assets.finger_match.png";
                using (var s = asm.GetManifestResourceStream(resName))
                {
                    if (s != null) return Image.FromStream(s);
                }
            }
            catch { }

            // Fallback: simple programmatic image
            int w = 320, h = 400;
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                var pen = new Pen(Color.FromArgb(0, 160, 0), 6);
                g.DrawEllipse(pen, 20, 20, w - 40, h - 80);
                var penThin = new Pen(Color.FromArgb(0, 150, 0), 4);
                for (int i = 0; i < 6; i++)
                {
                    var rect = new Rectangle(30 + i * 8, 30 + i * 6, w - 60 - i * 16, h - 120 - i * 12);
                    g.DrawArc(penThin, rect, 200, 140);
                }
                var checkPen = new Pen(Color.FromArgb(0, 200, 0), 10) { EndCap = LineCap.Round, StartCap = LineCap.Round };
                var pts = new Point[] { new Point(w/2 - 40, h/2 + 20), new Point(w/2 - 5, h/2 + 60), new Point(w/2 + 80, h/2 - 10) };
                g.DrawLines(checkPen, pts);
            }
            return bmp;
        }

        public static Image GetNoMatchImage()
        {
            // Try to load embedded PNG resource first (Assembly resource name: BiometricApp.Assets.finger_no_match.png)
            try
            {
                var asm = typeof(EmbeddedImages).Assembly;
                var resName = "BiometricApp.Assets.finger_no_match.png";
                using (var s = asm.GetManifestResourceStream(resName))
                {
                    if (s != null) return Image.FromStream(s);
                }
            }
            catch { }

            // Fallback: simple programmatic image
            int w = 320, h = 400;
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                var pen = new Pen(Color.FromArgb(200, 0, 0), 6);
                g.DrawEllipse(pen, 20, 20, w - 40, h - 80);
                var penThin = new Pen(Color.FromArgb(180, 0, 0), 4);
                for (int i = 0; i < 6; i++)
                {
                    var rect = new Rectangle(30 + i * 8, 30 + i * 6, w - 60 - i * 16, h - 120 - i * 12);
                    g.DrawArc(penThin, rect, 200, 140);
                }
                var crossPen = new Pen(Color.FromArgb(220, 0, 0), 12) { EndCap = LineCap.Round, StartCap = LineCap.Round };
                g.DrawLine(crossPen, new Point(70, 100), new Point(w - 70, h - 100));
                g.DrawLine(crossPen, new Point(w - 70, 100), new Point(70, h - 100));
            }
            return bmp;
        }
    }
}
