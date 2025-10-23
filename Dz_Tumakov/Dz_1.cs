
using Dz_Tumakov_BankType;
using Ex_7_3;

namespace Dz_Building
{
    class Building
    {
        private static long lastAddress = 0;
        private long buildingAddress;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;

        private long NextBuildingAddress()
        {
            return ++lastAddress;
        }

        public Building(double height, int floors, int apartments, int entrances)
        {
            buildingAddress = NextBuildingAddress();
            this.height = height;
            this.floors = floors;
            this.apartments = apartments;
            this.entrances = entrances;
        }


        public long Id
        {
            get { return buildingAddress; }
        }

        public double Height
        {
            get { return height; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Высота здания должна быть положительной");
                height = value;
            }
        }
        
        public int Floors
        {
            get { return floors; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Количество этажей должно быть положительным");
                floors = value;
            }
        }
        
        public int Apartments
        {
            get { return apartments; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Количество квартир должно быть положительным");
                apartments = value;
            }
        }
        
        public int Entrances
        {
            get { return entrances; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Количество подъездов должно быть положительным");
                entrances = value;
            }
        }
        
        private double FloorHeight()
        {
            return Math.Round(height / floors, 2);
        }
        
        private int ApartmentPerEntrance()
        {
            return apartments / entrances;
        }
        
        private int AverageAptPerFloor()
        {
            return (apartments / entrances)/floors;
        }
        
        public void PrintInfo()
        {
            Console.WriteLine($"Адрес здания: {buildingAddress}");
            Console.WriteLine($"Высота здания: {height}m");
            Console.WriteLine($"Количество этажей: {floors}");
            Console.WriteLine($"Количество квартир: {apartments}");
            Console.WriteLine($"Количество подъездов: {entrances}");
            Console.WriteLine($"Средняя высота этажа: {FloorHeight()}m");
            Console.WriteLine($"Количество квартир в подъезде: {ApartmentPerEntrance()}");
            Console.WriteLine($"Среднее количество квартир на этаже: {AverageAptPerFloor()}");
        }
    }

    public class Homework_1
    {
        public static void Hw_1()
        {
            Console.WriteLine("\n\tДомашнее задание 1\n");
            Building building = new Building(27, 9, 108, 3);
            building.PrintInfo();

        }
    }

}
