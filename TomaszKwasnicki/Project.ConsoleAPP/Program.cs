using System;
using System.Globalization;
using Project.Model;
using Project.Services;

namespace Project.ConsoleAPP
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("=== IOT SYSTEM MANAGER ===");

            var manager = new IOT_Manager();
            SeedInitialData(manager);

            PrintHelp();

            while (true)
            {
                Console.Write("\nWpisz frazę / komendę: ");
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
                else if (cmd.Contains("dodaj pokoj") || cmd.Contains("dodaj pokój") || cmd.Contains("nowy pokoj") || cmd.Contains("nowy pokój"))
                {
                    AddRoomInteractive(manager, rawInput);
                }
                else if (cmd.Contains("dodaj sensor") || cmd.Contains("nowy sensor") || cmd.Contains("dodaj czujnik"))
                {
                    AddSensorInteractive(manager, rawInput);
                }
                else if (cmd.Contains("dodaj urzadzenie") || cmd.Contains("dodaj urządzenie") || cmd.Contains("nowe urzadzenie") || cmd.Contains("nowe urządzenie"))
                {
                    AddActuatorInteractive(manager, rawInput);
                }
                else if (cmd.Contains("srednia") || cmd.Contains("średnia") || cmd.Contains("avg"))
                {
                    string roomName = ExtractRoomName(cmd, manager);
                    double avg = manager.SaveAverageForRoom(roomName);
                    Console.WriteLine($"Obliczono i zapisano średnią dla pokoju '{roomName}': {avg:F2}");
                }
                else if (cmd.Contains("stale") || cmd.Contains("stałe") || cmd.Contains("konfiguracja"))
                {
                    string roomName = ExtractRoomName(cmd, manager);
                    int count = manager.SaveFixedDataForRoom(roomName);
                    Console.WriteLine($"Zapisano {count} rekordów danych stałych dla pokoju '{roomName}'.");
                }
                else if (cmd.Contains("zapisz wszystko") || cmd.Contains("zapisz") || cmd.Contains("baza"))
                {
                    manager.SaveDataToDB();
                    Console.WriteLine("Zapisano dane stałe oraz średnie dla wszystkich pokoi do bazy.");
                }
                else if (cmd.Contains("historia") || cmd.Contains("logi"))
                {
                    ShowRoomHistoryInteractive(manager, cmd);
                }
                else if (cmd.Contains("status") || cmd.Contains("pokoje") || cmd.Contains("urzadzenia") || cmd.Contains("urządzenia"))
                {
                    manager.UpdateDashboard();
                    PrintRoomsStatus(manager);
                }
                else
                {
                    Console.WriteLine($"Nie rozpoznano frazy: '{rawInput}'. Wpisz 'pomoc', aby zobaczyć dostępne komendy.");
                }
            }
        }

        private static void AddRoomInteractive(IOT_Manager manager, string rawInput)
        {
            string? roomName = ExtractArgumentAfterPrefix(rawInput, new[]
            {
                "dodaj pokoj", "dodaj pokój", "nowy pokoj", "nowy pokój"
            });

            if (string.IsNullOrWhiteSpace(roomName))
            {
                Console.Write("Podaj nazwę nowego pomieszczenia: ");
                roomName = Console.ReadLine()?.Trim();
            }

            if (string.IsNullOrWhiteSpace(roomName))
            {
                Console.WriteLine(" Nazwa pomieszczenia nie może być pusta.");
                return;
            }

            manager.AddRoom(roomName);
            Console.WriteLine($" Pomieszczenie '{roomName}' jest gotowe w systemie.");

            Console.Write("Czy chcesz od razu dodać urządzenie lub sensor do tego pokoju? (t/n): ");
            string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (answer is "t" or "tak" or "y")
            {
                Console.Write("Co chcesz dodać? ('sensor' / 'urzadzenie'): ");
                string? kind = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (kind is "sensor" or "czujnik")
                {
                    AddSensorForSpecificRoom(manager, roomName);
                }
                else
                {
                    AddActuatorForSpecificRoom(manager, roomName);
                }
            }
        }

        private static void AddSensorInteractive(IOT_Manager manager, string rawInput)
        {
            string? targetRoom = ExtractArgumentAfterPrefix(rawInput, new[]
            {
                "dodaj sensor", "nowy sensor", "dodaj czujnik"
            });

            if (string.IsNullOrWhiteSpace(targetRoom))
            {
                targetRoom = AskForRoomName(manager);
            }

            if (string.IsNullOrWhiteSpace(targetRoom))
                return;

            manager.AddRoom(targetRoom);
            AddSensorForSpecificRoom(manager, targetRoom);
        }

        private static void AddSensorForSpecificRoom(IOT_Manager manager, string roomName)
        {
            Console.WriteLine("Wybierz typ sensora:");
            Console.WriteLine("  1 - TemperatureSensor (temperatura)");
            Console.WriteLine("  2 - HumiditySensor (wilgotność)");
            Console.Write("Twój wybór (1/2): ");
            string? choice = Console.ReadLine()?.Trim();

            Console.Write("Podaj nazwę sensora: ");
            string? name = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                name = choice == "2" ? $"Wilg_{roomName}" : $"Temp_{roomName}";

            if (choice == "2")
            {
                float critVal = ReadFloat("Podaj wartość krytyczną wilgotności (np. 65): ", 65.0f);
                var humSensor = new HumiditySensor
                {
                    Name = name,
                    CritVal = critVal
                };
                manager.RegisterDeviceToRoom(roomName, humSensor);
                Console.WriteLine($"Dodano sensor wilgotności '{name}' (crit: {critVal}) do pokoju '{roomName}'.");
            }
            else
            {
                float minTemp = ReadFloat("Podaj minimalną temperaturę (np. 18): ", 18.0f);
                float maxTemp = ReadFloat("Podaj maksymalną temperaturę (np. 24): ", 24.0f);
                var tempSensor = new TemperatureSensor
                {
                    Name = name,
                    MinTemp = minTemp,
                    MaxTemp = maxTemp
                };
                manager.RegisterDeviceToRoom(roomName, tempSensor);
                Console.WriteLine($"Dodano sensor temperatury '{name}' [{minTemp}..{maxTemp}] do pokoju '{roomName}'.");
            }
        }

        private static void AddActuatorInteractive(IOT_Manager manager, string rawInput)
        {
            string? targetRoom = ExtractArgumentAfterPrefix(rawInput, new[]
            {
                "dodaj urzadzenie", "dodaj urządzenie", "nowe urzadzenie", "nowe urządzenie"
            });

            if (string.IsNullOrWhiteSpace(targetRoom))
            {
                targetRoom = AskForRoomName(manager);
            }

            if (string.IsNullOrWhiteSpace(targetRoom))
                return;

            manager.AddRoom(targetRoom);
            AddActuatorForSpecificRoom(manager, targetRoom);
        }

        private static void AddActuatorForSpecificRoom(IOT_Manager manager, string roomName)
        {
            Console.WriteLine("Wybierz typ urządzenia wykonawczego:");
            Console.WriteLine("  1 - Radiator (grzejnik)");
            Console.WriteLine("  2 - AirCondition (klimatyzacja)");
            Console.WriteLine("  3 - LedStrip (taśma LED)");
            Console.WriteLine("  4 - Ventilation (wentylacja)");
            Console.Write("Twój wybór (1-4), Wszystkie inne wartosci przypisują do radiatora: ");
            string? choice = Console.ReadLine()?.Trim();

            Console.Write("Podaj nazwę urządzenia: ");
            string? name = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    {
                        float targetTemp = ReadFloat("Podaj temperaturę docelową grzejnika (min. 5, max: 75): ", 21.5f);
                        if (targetTemp < 5.0f || targetTemp > 75.0f)
                        {
                            Console.WriteLine("Temperatura docelowa w grzejnika musi mieć od 5 - 75 stopni");
                            break;
                        }

                        var rad = new Radiator { Name = string.IsNullOrWhiteSpace(name) ? $"Grzejnik_{roomName}" : name };
                        rad.SetTargetTemperature(targetTemp);

                        manager.RegisterDeviceToRoom(roomName, rad);
                        Console.WriteLine($"[OK] Dodano Radiator '{rad.Name}' do pokoju '{roomName}'.");
                        break;
                    }
                case "2":
                    {
                        var ac = new AirCondition { Name = string.IsNullOrWhiteSpace(name) ? $"Klima_{roomName}" : name };
                        Console.Write("Podaj tryb pracy (np. Auto, Cool, Heat): ");
                        string? mode = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(mode))
                            ac.SetMode(mode);

                        float targetTemp = ReadFloat("Podaj temperaturę docelową (min. 16 - 30 ): ", 28.0f);
                        if (targetTemp > 30.0f || targetTemp < 16.0f)
                        {
                            Console.WriteLine("Temperatura docelowa w klimatyzacji musi mieć od 16 - 30 stopni");
                            break;
                        }

                        ac.SetTargetTemperature(targetTemp);

                        manager.RegisterDeviceToRoom(roomName, ac);
                        Console.WriteLine($"Dodano AirCondition '{ac.Name}' do pokoju '{roomName}'.");
                        break;
                    }
                case "3":
                    {
                        var led = new LedStrip { Name = string.IsNullOrWhiteSpace(name) ? $"LED_{roomName}" : name };
                        Console.Write("Podaj kolor HEX (np. #FFAA00): ");
                        string? hex = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(hex))
                            led.SetColor(hex);

                        int brightness = ReadInt("Podaj jasność (0-100): ", 80);
                        led.SetBrightness(brightness);

                        manager.RegisterDeviceToRoom(roomName, led);
                        Console.WriteLine($"[OK] Dodano LedStrip '{led.Name}' do pokoju '{roomName}'.");
                        break;
                    }
                case "4":
                    {
                        var vent = new Ventilation { Name = string.IsNullOrWhiteSpace(name) ? $"Wentylacja_{roomName}" : name };
                        int speed = ReadInt("Podaj prędkość wentylatora (0-100): ", 50);
                        vent.SetFanSpeed(speed);

                        manager.RegisterDeviceToRoom(roomName, vent);
                        Console.WriteLine($"[OK] Dodano Ventilation '{vent.Name}' do pokoju '{roomName}'.");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("[!] Niepoprawny wybór — przerywam dodawanie urządzenia.");
                        break;
                    }
            }
        }

        private static void ShowRoomHistoryInteractive(IOT_Manager manager, string cmd)
        {
            string roomName = ExtractRoomName(cmd, manager);

            bool explicitRoomMentioned = false;
            foreach (var r in manager.Rooms)
            {
                if (!string.IsNullOrWhiteSpace(r.Field) && cmd.Contains(r.Field.ToLowerInvariant()))
                {
                    roomName = r.Field;
                    explicitRoomMentioned = true;
                    break;
                }
            }

            if (!explicitRoomMentioned)
            {
                Console.Write("Podaj nazwę pomieszczenia dla historii (lub Enter dla '" + roomName + "'): ");
                string? typedRoom = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(typedRoom))
                {
                    roomName = typedRoom;
                }
            }

            var allRecords = manager.GetRecentAverages(50);
            var roomRecords = allRecords
                .Where(r => r.RoomName.Equals(roomName, StringComparison.OrdinalIgnoreCase))
                .Take(10)
                .ToList();

            Console.WriteLine($"--- Historia pomiarów/średnich dla pomieszczenia: {roomName} ---");
            if (roomRecords.Count == 0)
            {
                Console.WriteLine($"Brak zapisanych rekordów historii dla pomieszczenia '{roomName}'.");
                return;
            }

            foreach (var rec in roomRecords)
            {
                Console.WriteLine($"#{rec.Id} | [{rec.SavedAt:yyyy-MM-dd HH:mm:ss}] {rec.RoomName}: {rec.AverageValue:F2}");
            }
        }

        private static string AskForRoomName(IOT_Manager manager)
        {
            if (manager.Rooms.Count > 0)
            {
                Console.WriteLine("Dostępne pokoje: " + string.Join(", ", manager.Rooms.Select(r => r.Field)));
            }

            Console.Write("Podaj nazwę pomieszczenia: ");
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Nie podano nazwy pomieszczenia.");
                return string.Empty;
            }

            return input;
        }

        private static string? ExtractArgumentAfterPrefix(string rawInput, string[] prefixes)
        {
            string lower = rawInput.Trim().ToLowerInvariant();
            foreach (var prefix in prefixes)
            {
                if (lower.StartsWith(prefix))
                {
                    string rest = rawInput.Trim().Substring(prefix.Length).Trim();
                    if (!string.IsNullOrWhiteSpace(rest))
                        return rest;
                }
            }
            return null;
        }

        private static float ReadFloat(string prompt, float defaultValue)
        {
            Console.Write(prompt);
            string? txt = Console.ReadLine()?.Trim().Replace(',', '.');
            if (float.TryParse(txt, NumberStyles.Float, CultureInfo.InvariantCulture, out float val))
                return val;
            return defaultValue;
        }

        private static int ReadInt(string prompt, int defaultValue)
        {
            Console.Write(prompt);
            string? txt = Console.ReadLine()?.Trim();
            if (int.TryParse(txt, out int val))
                return val;
            return defaultValue;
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
            Console.WriteLine("  dodaj pokoj [nazwa]      - dodaje nowe pomieszczenie (i opcjonalnie sprzęt)");
            Console.WriteLine("  dodaj sensor [pokoj]     - dodaje sensor temperatury lub wilgotności do pokoju");
            Console.WriteLine("  dodaj urzadzenie [pokoj] - dodaje Radiator, AirCondition, LedStrip lub Ventilation");
            Console.WriteLine("  historia [pokoj]         - wyświetla historię dla wybranego pomieszczenia");
            Console.WriteLine("  srednia [pokoj]          - liczy i zapisuje średnią z sensorów (np. 'srednia salon')");
            Console.WriteLine("  stale [pokoj]            - zapisuje dane stałe / progi urządzeń do bazy");
            Console.WriteLine("  zapisz                   - zapisuje dane stałe i średnie dla wszystkich pokoi");
            Console.WriteLine("  status                   - wyświetla pokoje i przypisane urządzenia");
            Console.WriteLine("  pomoc                    - wyświetla tę listę");
            Console.WriteLine("  koniec                   - zamyka program");
        }
    }
}