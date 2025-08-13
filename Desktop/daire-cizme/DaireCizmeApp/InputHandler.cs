using System;

namespace DaireCizmeApp
{
    public class InputHandler
    {
        public double GetRadiusFromUser()
        {
            double radius;
            while (true)
            {
                Console.Write("Lütfen dairenin yarıçapını giriniz: ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out radius) && radius > 0)
                {
                    return radius;
                }

                Console.WriteLine("Geçersiz giriş! Lütfen pozitif bir sayı girin.\n");
            }
        }
    }
}
