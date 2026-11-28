
using System;
using System.Collections.Generic;

namespace Zadania
{

    public class Car
    {
        private string _brand;
        private string _model;
        private int _doorCount;
        private float _engineVolume;
        private double _avgConsump;
        private string _registrationNumber;

        private static int carCount = 0;

        public string Brand
        {
            get { return _brand; }
            set { _brand = value; }
        }

        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }

        public int DoorCount
        {
            get { return _doorCount; }
            set { _doorCount = value; }
        }

        public float EngineVolume
        {
            get { return _engineVolume; }
            set { _engineVolume = value; }
        }

        public double AvgConsump
        {
            get { return _avgConsump; }
            set { _avgConsump = value; }
        }

        public string RegistrationNumber
        {
            get { return _registrationNumber; }
            set { _registrationNumber = value; }
        }

        public static int CarCount
        {
            get { return carCount; }
            private set { carCount = value; }
        }


        public Car() : this("", "", 0, 0, 0, "")
        {
        }


        public Car(string brand, string model, int doorCount,
            float engineVolume, double avgConsump,
            string registrationNumber)
        {
            _brand = brand;
            _model = model;
            _doorCount = doorCount;
            _engineVolume = engineVolume;
            _avgConsump = avgConsump;
            _registrationNumber = registrationNumber;

            carCount++;
        }


        public double CalculateFuelConsumption(double roadLength)
        {
            return _avgConsump * roadLength / 100.0;
        }


        public double CalculateCostOfTheTrip(
            double roadLength, double petrolCost)
        {
            return CalculateFuelConsumption(roadLength) * petrolCost;
        }

        public override string ToString()
        {
            return string.Format(
                "Samochód: {0}/{1}/{2}/{3}/{4}/{5}",
                _brand, _model, _doorCount, _engineVolume,
                _avgConsump, _registrationNumber);
        }
    }



    public class Garage
    {
        private List<Car> _cars;
        private string _address;
        private int _capacity;

        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        public int Capacity
        {
            get { return _capacity; }
            set { _capacity = value; }
        }

        public int CarsCount
        {
            get { return _cars.Count; }
        }


        public Garage() : this("", 0)
        {
        }


        public Garage(string address, int capacity)
        {
            _address = address;
            _capacity = capacity;
            _cars = new List<Car>(_capacity);
        }


        public bool CarIn(Car car)
        {
            if (car == null || _cars.Count >= _capacity)
                return false;

            foreach (Car c in _cars)
            {
                if (c.Equals(car))
                    return false;
            }

            _cars.Add(car);
            return true;
        }


        public Car? CarOut()
        {
            if (_cars.Count == 0)
                return null;

            Car car = _cars[_cars.Count - 1];

            _cars.RemoveAt(_cars.Count - 1);

            return car;
        }

        public bool CarOut(Car car)
        {
            return _cars.Remove(car);
        }


        public Car? CarOut(string registrationNumber)
        {
            if (string.IsNullOrWhiteSpace(registrationNumber))
                return null;

            for (int i = 0; i < _cars.Count; i++)
            {
                if (_cars[i].RegistrationNumber == registrationNumber)
                {
                    Car car = _cars[i];
                    _cars.RemoveAt(i);

                    return car;
                }
            }

            return null;
        }

            public IEnumerable<Car> GetCarsByBrand(string brand)
            {
                List<Car> result = new List<Car>();

                foreach (Car car in _cars)
                {
                    if (car.Brand == brand)
                    {
                        result.Add(car);
                    }
                }

                return result;
            }


        public double CalculateAverageFuelConsumption()
        {
            double sum = 0;

            foreach (Car car in _cars)
            {
                sum += car.AvgConsump;
            }

            if (_cars.Count == 0)
                return 0;

            return sum / _cars.Count;
        }

        public override string ToString()
        {
            string s = string.Format(
                "Garaż {0} ({1}/{2} samochodów):",
                _address, _cars.Count, _capacity);

            foreach (Car car in _cars)
            {
                s += "\n- " + car;
            }

            return s;
        }
    }



    public class Person
    {
        private List<Car> _cars;

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }

        public int CarsCount
        {
            get { return _cars.Count; }
        }

        public static int MaxCarCount { get; private set; } = 3;

        // Konstruktor domyslny
        public Person() : this("", "", "")
        {
        }


        public Person(string firstName, string lastName,
            string address)
        {
            FirstName = firstName;
            LastName = lastName;
            Address = address;

            _cars = new List<Car>();
        }


        public Person(string firstName, string lastName,
            string address, List<Car> cars)
            : this(firstName, lastName, address)
        {
            foreach (Car car in cars)
            {
                AddCar(car);
            }
        }

        public bool CanAddCar()
        {
            return _cars.Count < MaxCarCount;
        }


        public bool CanRemoveCar(Car car)
        {
            return _cars.Contains(car);
        }

        public bool AddCar(Car car)
        {
            if (car == null || !CanAddCar())
                return false;

            if (_cars.Contains(car))
                return false;

            _cars.Add(car);

            return true;
        }

        public bool RemoveCar(Car car)
        {
            if (!CanRemoveCar(car))
                return false;

            return _cars.Remove(car);
        }


        public bool RemoveCar(string registrationNumber)
        {
            if (string.IsNullOrWhiteSpace(registrationNumber))
                return false;

            for (int i = 0; i < _cars.Count; i++)
            {
                if (_cars[i].RegistrationNumber == registrationNumber)
                {
                    _cars.RemoveAt(i);

                    return true;
                }
            }

            return false;
        }

        public override string ToString()
        {
            string s = string.Format(
                "Osoba: {0} {1}/{2}/{3}/posiadane samochody:\n",
                FirstName, LastName, Address, CarsCount);

            foreach (Car car in _cars)
            {
                s += "- " + car + "\n";
            }

            return s;
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            // Zadanie 1
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testowanie klasy Car");
            Console.WriteLine("----------------------------------------");

            Car car1 = new Car();
            Console.WriteLine(car1);

            Car car2 = new Car(
                "Fiat", "500", 2, 1.2f, 5.2, "FI500");
            Console.WriteLine(car2);

            Car car3 = new Car(
                "Tesla", "Model S", 4, 0f, 15.0, "TS100");
            Console.WriteLine(car3);

            // Testowanie wlasciwosci
            car1.Brand = "BMW";
            car1.Model = "X5";
            car1.DoorCount = 5;
            car1.EngineVolume = 3.0f;
            car1.AvgConsump = 9.5;
            car1.RegistrationNumber = "BMW1234";

            Console.WriteLine(car1);

            double roadLength = 200;
            double petrolCost = 5.2;

            double fuelConsumption =
                car2.CalculateFuelConsumption(roadLength);

            Console.WriteLine(
                $"Zużycie paliwa dla {roadLength} km: {fuelConsumption:F2} litrów");

            double tripCost =
                car2.CalculateCostOfTheTrip(roadLength, petrolCost);

            Console.WriteLine(
                $"Koszt paliwa dla {roadLength} km: {tripCost:F2} PLN");

            Console.WriteLine(
                "Liczba samochodów stworzonych: " + Car.CarCount);

            Console.WriteLine("Opis samochodu car3: " + car3);


            // Zadanie 2
            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testowanie klasy Garage");
            Console.WriteLine("----------------------------------------");

            Garage garage = new Garage("Garaż przy ul. Kwiatowej", 2);

            Console.WriteLine("Adres garażu: " + garage.Address);
            Console.WriteLine("Pojemność garażu: " + garage.Capacity);
            Console.WriteLine("Liczba samochodów: " + garage.CarsCount);

            Console.WriteLine("Dodawanie samochodów do garażu...");

            garage.CarIn(car1);
            garage.CarIn(car2);

            Console.WriteLine(garage);

            bool addedAgain = garage.CarIn(car1);

            Console.WriteLine(
                "Próba ponownego dodania car1: " + addedAgain);

            Console.WriteLine(
                "Próba dodania do pełnego garażu: " + garage.CarIn(car3));

            garage.CarOut(car1);

            Console.WriteLine("Po usunięciu car1:");
            Console.WriteLine(garage);

            Car? carOut = garage.CarOut();

            Console.WriteLine(
                "Samochód wyjęty z garażu: " +
                (carOut != null ? carOut.ToString() : "Brak"));

            garage.CarIn(car2);

            carOut = garage.CarOut("FI500");

            Console.WriteLine(
                "Samochód usunięty według rejestracji: " +
                (carOut != null ? carOut.ToString() : "Brak"));

            garage.CarIn(car1);
            garage.CarIn(car2);

            Console.WriteLine("Samochody marki Fiat w garażu:");

            foreach (Car c in garage.GetCarsByBrand("Fiat"))
            {
                Console.WriteLine(c);
            }

            double avgFuelConsump =
                garage.CalculateAverageFuelConsumption();

            Console.WriteLine(
                $"Średnie zużycie paliwa: {avgFuelConsump:F2} l/100km");


            // Zadanie 3
            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Testowanie klasy Person");
            Console.WriteLine("----------------------------------------");

            Person person1 = new Person();
            Console.WriteLine(person1);

            Person person2 = new Person(
                "Jan", "Kowalski", "ul. Kwiatowa 10");

            Console.WriteLine(person2);

            Console.WriteLine("Dodawanie samochodów:");

            Console.WriteLine(person2.AddCar(car1));
            Console.WriteLine(person2.AddCar(car2));
            Console.WriteLine(person2.AddCar(car3));

            Console.WriteLine(person2);

            Console.WriteLine(
                "Liczba samochodów: " + person2.CarsCount);

            Console.WriteLine(
                "Maksymalna liczba samochodów: " + Person.MaxCarCount);

            Car car4 = new Car(
                "Audi", "A4", 4, 2.0f, 7.5, "AUDI123");

            Console.WriteLine(
                "Próba dodania czwartego samochodu: " +
                person2.AddCar(car4));

            Console.WriteLine(
                "Próba ponownego dodania samochodu: " +
                person2.AddCar(car1));

            Console.WriteLine(
                "Czy można dodać samochód: " + person2.CanAddCar());

            Console.WriteLine(
                "Czy można usunąć car1: " + person2.CanRemoveCar(car1));

            person2.RemoveCar(car1);

            Console.WriteLine("Po usunięciu car1:");
            Console.WriteLine(person2);

            person2.RemoveCar("FI500");

            Console.WriteLine("Po usunięciu FI500:");
            Console.WriteLine(person2);

            Console.WriteLine(
                "Dodawanie car4: " + person2.AddCar(car4));

            Console.WriteLine(person2);

            // Testowanie konstruktora z lista
            List<Car> cars = new List<Car>();

            cars.Add(car1);
            cars.Add(car2);
            cars.Add(car3);
            cars.Add(car4);

            Person person3 = new Person(
                "Anna", "Nowak", "ul. Polna 5", cars);

            Console.WriteLine(person3);

            Console.WriteLine(
                "Liczba samochodów osoby: " + person3.CarsCount);

            Console.WriteLine(
                "Liczba wszystkich utworzonych samochodów: " +
                Car.CarCount);

            Console.ReadKey();
        }
    }
}
