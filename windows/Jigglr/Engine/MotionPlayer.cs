using System;
using System.Threading.Tasks;
using Jigglr.Core;
using Jigglr.Platform;

namespace Jigglr.Engine
{
    /// <summary>Speelt één "jiggle" af: beweging volgens patroon en bereik, plus optioneel scrollen, klikken en een stille toets.</summary>
    internal static class MotionPlayer
    {
        public static async Task Play(Settings prefs, Random rng)
        {
            var start = InputSimulator.CursorPosition;
            bool natural = prefs.NaturalVariation;
            var desktop = InputSimulator.VirtualDesktop;

            foreach (var point in Patterns.Path(start, prefs.Pattern, prefs.Range, natural, desktop, rng))
            {
                InputSimulator.MoveTo(point);
                await Task.Delay(natural ? rng.Next(10, 29) : 16);
                // Stop direct als de gebruiker de muis zelf pakt.
                if (PointD.Distance(InputSimulator.CursorPosition, point) > 25) return;
            }

            if (prefs.Scroll != ScrollDirection.Off)
            {
                int dy = prefs.Scroll == ScrollDirection.Horizontal ? 0 : 1;
                int dx = prefs.Scroll == ScrollDirection.Vertical ? 0 : 1;
                InputSimulator.Scroll(dx, dy);
                await Task.Delay(60);
                InputSimulator.Scroll(-dx, -dy);
            }

            if (prefs.ClickEnabled)
            {
                foreach (var c in prefs.ClickPoints.ToArray())
                {
                    var p = new PointD(c.X + (natural ? rng.Next(-2, 3) : 0), c.Y + (natural ? rng.Next(-2, 3) : 0));
                    InputSimulator.MoveTo(p);
                    await Task.Delay(80);
                    InputSimulator.Click();
                    await Task.Delay(natural ? rng.Next(120, 301) : 150);
                }
            }

            if (prefs.ReturnToStart || (prefs.ClickEnabled && prefs.ClickPoints.Count > 0))
                InputSimulator.MoveTo(start);

            if (prefs.SilentKeyPress) InputSimulator.SilentKeyPress();
        }
    }
}
