using System;
namespace DaireCizmeApp
{
    public class CircleDrawer
    {
        public void DrawCircle(double radius)
        {
            double thickness = 0.4; //çizgi kalınlığı
            char symbol = '*'; //daireyi çizecek karakter

            double rIn = radius - thickness;
            double rOut = radius + thickness;

            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < rOut; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= rOut * rOut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(' ');
                    }
                }
                Console.WriteLine();
            }

        }
    }
}