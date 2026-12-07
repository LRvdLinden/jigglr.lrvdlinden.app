using System;
using System.Collections.Generic;

namespace Jigglr.Core
{
    public struct PointD
    {
        public double X, Y;
        public PointD(double x, double y) { X = x; Y = y; }
        public static double Distance(PointD a, PointD b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
        public override string ToString() => $"({X:0.#}, {Y:0.#})";
    }

    public struct RectD
    {
        public double Left, Top, Right, Bottom;
        public RectD(double l, double t, double r, double b) { Left = l; Top = t; Right = r; Bottom = b; }
        public bool IsEmpty => Right <= Left || Bottom <= Top;
        public PointD Clamp(PointD p) => new PointD(Math.Max(Left, Math.Min(Right - 1, p.X)), Math.Max(Top, Math.Min(Bottom - 1, p.Y)));
    }

    /// <summary>Bewegingspaden per patroon (puur, testbaar). Coördinaten in schermpixels, oorsprong linksboven.</summary>
    public static class Patterns
    {
        /// <summary>Maximale afstand in pixels vanaf de huidige positie (null = heel scherm).</summary>
        public static double? Distance(MoveRange r) => r switch
        {
            MoveRange.Small => 4,
            MoveRange.Medium => 60,
            _ => null,
        };

        public static List<PointD> Path(PointD s, MovePattern pattern, MoveRange range, bool natural, RectD desktop, Random rng)
        {
            double d = Distance(range) ?? 300;
            double J() => natural ? (rng.NextDouble() * 0.7 - 0.35) * Math.Min(d, 6) : 0;
            var pts = new List<PointD>();

            switch (pattern)
            {
                case MovePattern.Nudge:
                {
                    double step = Math.Max(1, d / 2);
                    pts.Add(new PointD(s.X + step + J(), s.Y + J()));
                    pts.Add(s);
                    break;
                }
                case MovePattern.Circle:
                {
                    double r = Math.Max(2, d / 2);
                    for (int i = 1; i <= 16; i++)
                    {
                        double a = i / 16.0 * 2 * Math.PI;
                        pts.Add(new PointD(s.X + r * Math.Sin(a) + J(), s.Y - r + r * Math.Cos(a) + J()));
                    }
                    break;
                }
                case MovePattern.Zigzag:
                {
                    double w = Math.Max(2, d / 3);
                    for (int i = 1; i <= 6; i++)
                        pts.Add(new PointD(s.X + i * w / 2 + J(), s.Y + (i % 2 == 0 ? 0 : w) + J()));
                    pts.Add(s);
                    break;
                }
                default: // Wander
                {
                    PointD target;
                    if (range == MoveRange.Full && !desktop.IsEmpty)
                    {
                        target = new PointD(desktop.Left + rng.NextDouble() * (desktop.Right - desktop.Left - 1),
                                            desktop.Top + rng.NextDouble() * (desktop.Bottom - desktop.Top - 1));
                    }
                    else
                    {
                        double a = rng.NextDouble() * 2 * Math.PI;
                        target = new PointD(s.X + Math.Cos(a) * d, s.Y + Math.Sin(a) * d);
                    }
                    // Vloeiende boog met een zijwaartse knik, zoals een hand.
                    var bend = new PointD((s.Y - target.Y) * 0.2, (target.X - s.X) * 0.2);
                    int steps = Math.Max(8, Math.Min(40, (int)(PointD.Distance(s, target) / 12)));
                    for (int i = 1; i <= steps; i++)
                    {
                        double t = (double)i / steps;
                        double e = t * t * (3 - 2 * t);
                        double arc = Math.Sin(t * Math.PI);
                        pts.Add(new PointD(s.X + (target.X - s.X) * e + bend.X * arc + J(),
                                           s.Y + (target.Y - s.Y) * e + bend.Y * arc + J()));
                    }
                    break;
                }
            }

            if (!desktop.IsEmpty)
                for (int i = 0; i < pts.Count; i++) pts[i] = desktop.Clamp(pts[i]);
            return pts;
        }
    }
}
