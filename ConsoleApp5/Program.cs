
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LibraryManager
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var manager = new LibraryCollectionManager(args);
                manager.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Критическая ошибка: {ex.Message}");
            }
        }
    }
}
