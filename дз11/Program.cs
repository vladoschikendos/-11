using System;
using System.Reflection;

namespace BuildingApp
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class DeveloperAttribute : Attribute
    {
        public string DeveloperName { get; set; }
        public string Organization { get; set; }

        public DeveloperAttribute(string developerName, string organization)
        {
            DeveloperName = developerName;
            Organization = organization;
        }
    }

    
    [Developer("Иванов И.И.", "ООО СтройПроект")]
    public class Building
    {
        private static int _lastId = 0;
        private int _id;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        public int Id { get { return _id; } }

        public double Height
        {
            get { return _height; }
            set { _height = value; }
        }

        public int Floors
        {
            get { return _floors; }
            set { _floors = value; }
        }

        public int Apartments
        {
            get { return _apartments; }
            set { _apartments = value; }
        }

        public int Entrances
        {
            get { return _entrances; }
            set { _entrances = value; }
        }

        public Building(double height, int floors, int apartments, int entrances)
        {
            _id = ++_lastId;
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        public double GetFloorHeight()
        {
            return _floors > 0 ? _height / _floors : 0;
        }

        public double GetApartmentsPerEntrance()
        {
            return _entrances > 0 ? (double)_apartments / _entrances : 0;
        }

        public double GetApartmentsPerFloor()
        {
            return _floors > 0 ? (double)_apartments / _floors : 0;
        }

        public void Show()
        {
            Console.WriteLine($"--- Здание №{_id} ---");
            Console.WriteLine($"Высота: {_height} м");
            Console.WriteLine($"Этажей: {_floors}");
            Console.WriteLine($"Квартир: {_apartments}");
            Console.WriteLine($"Подъездов: {_entrances}");
            Console.WriteLine($"Высота этажа: {GetFloorHeight():F2} м");
            Console.WriteLine($"Квартир в подъезде: {GetApartmentsPerEntrance():F2}");
            Console.WriteLine($"Квартир на этаже: {GetApartmentsPerFloor():F2}");
        }

        public static int TotalBuildings()
        {
            return _lastId;
        }
    }


    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

           
            Building b = new Building(30, 10, 100, 4);
            b.Show();

            Type type = typeof(Building);
            object[] attrs = type.GetCustomAttributes(typeof(DeveloperAttribute), false);

            Console.WriteLine("\nИнформация об авторе класса Building:");
            foreach (DeveloperAttribute attr in attrs)
            {
                Console.WriteLine($"Разработчик:  {attr.DeveloperName}");
                Console.WriteLine($"Организация:  {attr.Organization}");
            }

            Console.ReadKey();
        }
    }
}