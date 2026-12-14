using System;
using System.Text;

namespace TrpoLab
{
    class Program
    {
        static void Main(string[] args)
        {
            // Русские буквы в консоли
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            AutobaseApp app = new AutobaseApp();
            app.Run();
        }
    }
}
