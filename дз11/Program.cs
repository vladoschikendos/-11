using System;

class Здание
{
    private int номер;
    private double высота;
    private int этажность;
    private int квартир;
    private int подъездов;

    private static int последнийНомер = 0;

    public Здание(double высота, int этажность, int квартир, int подъездов)
    {
        номер = ++последнийНомер;
        this.высота = высота;
        this.этажность = этажность;
        this.квартир = квартир;
        this.подъездов = подъездов;
    }

    public int Номер
    {
        get { return номер; }
    }

    public double Высота
    {
        get { return высота; }
        set { высота = value; }
    }

    public int Этажность
    {
        get { return этажность; }
        set { этажность = value; }
    }

    public int Квартир
    {
        get { return квартир; }
        set { квартир = value; }
    }

    public int Подъездов
    {
        get { return подъездов; }
        set { подъездов = value; }
    }

    public double ВысотаЭтажа()
    {
        return этажность > 0 ? высота / этажность : 0;
    }

    public double КвартирВПодъезде()
    {
        return подъездов > 0 ? (double)квартир / подъездов : 0;
    }

    public double КвартирНаЭтаже()
    {
        return этажность > 0 ? (double)квартир / этажность : 0;
    }

    public void Показать()
    {
        Console.WriteLine($"--- Здание №{номер} ---");
        Console.WriteLine($"Высота: {высота} м");
        Console.WriteLine($"Этажей: {этажность}");
        Console.WriteLine($"Квартир: {квартир}");
        Console.WriteLine($"Подъездов: {подъездов}");
        Console.WriteLine($"Высота этажа: {ВысотаЭтажа():F2} м");
        Console.WriteLine($"Квартир в подъезде: {КвартирВПодъезде():F2}");
        Console.WriteLine($"Квартир на этаже: {КвартирНаЭтаже():F2}");
    }

    public static int ВсегоЗданий()
    {
        return последнийНомер;
    }
}

class Здания
{
    private Здание[] массив = new Здание[10];

    public Здание this[int индекс]
    {
        get { return массив[индекс]; }
        set { массив[индекс] = value; }
    }

    public int Количество
    {
        get
        {
            int count = 0;
            for (int i = 0; i < массив.Length; i++)
            {
                if (массив[i] != null)
                    count++;
            }
            return count;
        }
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Здания всеЗдания = new Здания();

        всеЗдания[0] = new Здание(30, 10, 100, 4);
        всеЗдания[1] = new Здание(15, 5, 40, 2);
        всеЗдания[2] = new Здание(60, 20, 200, 6);

        for (int i = 0; i < всеЗдания.Количество; i++)
        {
            всеЗдания[i].Показать();
        }

        всеЗдания[0].Квартир = 120;
        всеЗдания[0].Подъездов = 5;
        всеЗдания[0].Показать();

        Console.WriteLine($"Всего создано зданий: {Здание.ВсегоЗданий()}");
        Console.ReadKey();
    }
}
