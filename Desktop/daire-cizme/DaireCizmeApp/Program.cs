using System;

namespace DaireCizmeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            //kullanıcıdan yarıçap al
            var inputHandler = new InputHandler();
            double radius = inputHandler.GetRadiusFromUser();

            //Daireyi çiz
            var circleDrawer = new CircleDrawer();
            circleDrawer.DrawCircle(radius);

            Console.WriteLine("\nDaire çizimi tamamlandı.");
        }
    }
}
