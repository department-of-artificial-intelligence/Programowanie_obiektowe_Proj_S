using System;
using Project.Services; 
using Project.Model;

namespace Project.ConsoleAPP
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- URUCHAMIANIE SYSTEMU SMART HOME afasdfsdasdfsdf---");

            // 1. Inicjalizacja warstwy Services (Menedżer zarządzania)asdf
            IIotManager iotManager = new IOT_Manager();

            // 2. Dodawanie nowego pokoju poprzez serwis
            iotManager.AddRoom("Salon");asdf

            // 3. Tworzenie obiektów z warstwy Model
            var radiator = new Radiator { Name = "Grzejnik - Salon" };
            var tempSensor = new TemperatureSensor { Name = "Czujnik teperatury - Salon", MaxTemp = 22, MinTemp = 20 };

            // 4. Użycie serwisu do zarządzania nowymi urządzeniami (rejestracja w pokoju)
            iotManager.RegisterDeviceToRoom("Salon", radiator);
            iotManager.RegisterDeviceToRoom("Salon", tempSensor);

            Console.WriteLine("\nKonfiguracja wstępna zakończona pomyślnie.");
            Console.ReadKey();
        }
    }
}