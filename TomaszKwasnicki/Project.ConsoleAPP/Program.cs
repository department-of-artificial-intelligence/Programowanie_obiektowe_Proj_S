using System;
using Project.Model;
using Project.Services;

namespace Project.ConsoleAPP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== SYSTEM SMART HOME (N-Tier + EF Core) ===");

            var manager = new IOT_Manager();
            SeedInitialData(manager);

            PrintHelp();

            while (true)
            {
                Console.Write("\nWpisz polecenie:");
                string? rawInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(rawInput))
                    continue;

                string cmd = rawInput.Trim().ToLowerInvariant();

                if (cmd is "koniec" or "exit" or "wyjdz" or "wyjdź")
                {
                    Console.WriteLine("Zamykanie aplikacji...");
                    break;
                }

                if (cmd is "pomoc" or "help" or "?")
                {
                    PrintHelp();
                }
                else if (cmd.Contains("srednia") || cmd.Contains("średnia") || cmd.Contains("avg"))
                {
                    string roomName = ExtractRoomName(cmd, manager);
                    double avg = manager.SaveAverageForRoom(roomName);
                    Console.WriteLine($"[OK] Obliczono i zapisano średnią dla pokoju '{roomName}': {avg:F2}");
                }
                else if (cmd.Contains("stale") || cmd.Contains("stałe") || cmd.Contains("konfiguracja"))
                {
                    string roomName = ExtractRoomName(cmd, manager);
                    int count = manager.SaveFixedDataForRoom(roomName);
                    Console.WriteLine($"[OK] Zapisano {count} rekordów danych stałych dla pokoju '{roomName}'.");
                }
                else if (cmd.Contains("zapisz wszystko") || cmd.Contains("zapisz") || cmd.Contains("baza"))
                {
                    manager.SaveDataToDB();
                    Console.WriteLine("[OK] Zapisano dane stałe oraz średnie dla wszystkich pokoi do bazy.");
                }
                else if (cmd.Contains("historia") || cmd.Contains("logi"))
                {
                    var records = manager.GetRecentAverages(5);
                    if (records.Count == 0)
                    {
                        Console.WriteLine("[INFO] Brak zapisanych średnich w bazie danych.");
                    }
                    else
                    {
                        Console.WriteLine("--- Ostatnie zapisane średnie ---");
                        foreach (var rec in records)
                        {
                            Console.WriteLine($"#{rec.Id} | [{rec.SavedAt:yyyy-MM-dd HH:mm:ss}] {rec.RoomName}: {rec.AverageValue:F2}");
                        }
                    }
                }
                else if (cmd.Contains("status") || cmd.Contains("pokoje") || cmd.Contains("urzadzenia") || cmd.Contains("urządzenia"))
                {
                    manager.UpdateDashboard();
                    PrintRoomsStatus(manager);
                }
                else
                {
                    Console.WriteLine($"[!] Nie rozpoznano frazy: '{rawInput}'. Wpisz 'pomoc', aby zobaczyć dostępne komendy.");
                }
            }
        }

        private static void SeedInitialData(IOT_Manager manager)
        {
            manager.AddRoom("Salon");
            manager.AddRoom("Sypialnia");

            var salonTemp = new TemperatureSensor
            {
                Name = "Czujnik_Temp_Salon",
                MinTemp = 18.0f,
                MaxTemp = 24.5f
            };

            var salonHum = new HumiditySensor
            {
                Name = "Czujnik_Wilg_Salon",
                CritVal = 65.0f
            };

            var salonRadiator = new Radiator
            {
                Name = "Grzejnik_Salon"
            };
            salonRadiator.SetTargetTemperature(21.5f);

            var salonLed = new LedStrip
            {
                Name = "LED_Salon"
            };
            salonLed.SetColor("#FFAA00");
            salonLed.SetBrightness(80);

            manager.RegisterDeviceToRoom("Salon", salonTemp);
            manager.RegisterDeviceToRoom("Salon", salonHum);
            manager.RegisterDeviceToRoom("Salon", salonRadiator);
            manager.RegisterDeviceToRoom("Salon", salonLed);

            var sypialniaAc = new AirCondition
            {
                Name = "Klimatyzacja_Sypialnia"
            };
            sypialniaAc.SetMode("Cool");
            sypialniaAc.SetTargetTemperature(20.0f);

            manager.RegisterDeviceToRoom("Sypialnia", sypialniaAc);
        }

        private static string ExtractRoomName(string cmd, IOT_Manager manager)
        {
            foreach (var room in manager.Rooms)
            {
                if (!string.IsNullOrWhiteSpace(room.Field) &&
                    cmd.Contains(room.Field.ToLowerInvariant()))
                {
                    return room.Field;
                }
            }

            return manager.Rooms.Count > 0 ? manager.Rooms[0].Field : "Salon";
        }

        private static void PrintRoomsStatus(IOT_Manager manager)
        {
            Console.WriteLine("--- Stan pokoi i urządzeń ---");
            foreach (var room in manager.Rooms)
            {
                Console.WriteLine($"Pokój: {room.Field} (Sensory: {room.SensorsList.Count}, Wykonawcze: {room.ActuatingDevices.Count})");
                foreach (var s in room.SensorsList)
                {
                    Console.WriteLine($"  - [Sensor] {s.Name} ({s.GetType().Name}) -> wartość: {s.ReadValue():F2}");
                }
                foreach (var a in room.ActuatingDevices)
                {
                    Console.WriteLine($"  - [Wykonawcze] {a.Name} ({a.GetType().Name}) -> włączone: {a.GetStatus()}");
                }
            }
        }

        private static void PrintHelp()
        {
            Console.WriteLine("\nDostępne frazy:");
            Console.WriteLine("  srednia [pokoj]  - liczy i zapisuje średnią z sensorów (np. 'srednia salon')");
            Console.WriteLine("  stale [pokoj]    - zapisuje dane stałe / progi urządzeń do bazy");
            Console.WriteLine("  zapisz           - zapisuje dane stałe i średnie dla wszystkich pokoi");
            Console.WriteLine("  historia         - wyświetla ostatnie zapisane średnie z bazy");
            Console.WriteLine("  status           - wyświetla pokoje i przypisane urządzenia");
            Console.WriteLine("  pomoc            - wyświetla tę listę");
            Console.WriteLine("  koniec           - zamyka program");
        }
    }
}