using System;
using System.Drawing;

namespace Hotel
{
    internal sealed class SliderPuzzle
    {
        internal const int sliderMaximum = 1000;

        private readonly Size imageSize;
        private readonly int frameOffset;

        internal SliderPuzzle(Size imageSize)
        {
            this.imageSize = imageSize;
            frameOffset = new Random().Next(150, 851);
        }

        internal Rectangle getImageBounds(Size area)
        {
            if (area.Width < 16 || area.Height < 16)
                return Rectangle.Empty;

            double scale = Math.Min(area.Width * 0.72 / imageSize.Width, area.Height * 0.92 / imageSize.Height);
            int width = Math.Max(2, (int)Math.Round(imageSize.Width * scale));
            int height = Math.Max(2, (int)Math.Round(imageSize.Height * scale));
            int x = (int)Math.Round((area.Width - width) * (frameOffset / (double)sliderMaximum));
            return new Rectangle(x, (area.Height - height) / 2, width, height);
        }

        internal Rectangle getSourceTile(int column, int row)
        {
            return getTile(new Rectangle(Point.Empty, imageSize), column, row);
        }

        internal Rectangle getTile(Rectangle bounds, int column, int row)
        {
            int halfWidth = bounds.Width / 2;
            int halfHeight = bounds.Height / 2;
            return new Rectangle(
                bounds.X + column * halfWidth,
                bounds.Y + row * halfHeight,
                column == 0 ? halfWidth : bounds.Width - halfWidth,
                row == 0 ? halfHeight : bounds.Height - halfHeight);
        }

        internal Rectangle getMovingTile(Size area, Rectangle slot, int value)
        {
            return new Rectangle(getSliderX(area, slot, value), slot.Y, slot.Width, slot.Height);
        }

        internal bool isSolved(Size area, int value)
        {
            Rectangle bounds = getImageBounds(area);
            if (bounds.IsEmpty || value < 0 || value > sliderMaximum)
                return false;

            Rectangle slot = getTile(bounds, 1, 1);
            int tolerance = Math.Max(2, (int)Math.Round(area.Width * 0.0125));
            return Math.Abs(getSliderX(area, slot, value) - slot.X) <= tolerance;
        }

        private static int getSliderX(Size area, Rectangle slot, int value)
        {
            return (int)Math.Round((area.Width - slot.Width) * (value / (double)sliderMaximum));
        }
    }
}
