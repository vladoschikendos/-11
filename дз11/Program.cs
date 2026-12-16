using System;

class Здание
{
    private int номер;
    private double высота;
    private int этажность;
    private int квартир;
    private int подъездов;

    private static int последнийНомер = 0;

    private static int СледующийНомер()
    {
        последнийНомер++;
        return последнийНомер;
    }

    public Здание(double высота, int этажность, int квартир, int подъездов)
    {
        номер = СледующийНомер();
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
        if (этажность == 0) return 0;
        return высота / этажность;
    }

    public double КвартирВПодъезде()
    {
        if (подъездов == 0) return 0;
        return (double)квартир / подъездов;
    }

    public double КвартирНаЭтаже()
    {
        int всегоЭтажей = этажность * подъездов;
        if (всегоЭтажей == 0) return 0;
        return (double)квартир / всегоЭтажей;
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

    public static int ВсегоЗданий() => последнийНомер;
}

class Program
{
    static void Main()
    {
        Здание z1 = new Здание(30, 10, 100, 4);
        Здание z2 = new Здание(15, 5, 40, 2);
        Здание z3 = new Здание(60, 20, 200, 6);

        z1.Показать();
        z2.Показать();
        z3.Показать();

        
        z1.Квартир = 120;
        z1.Подъездов = 5;
        z1.Высота = 32;
        z1.Этажность = 12;

        z1.Показать();

        Console.WriteLine($"Всего создано зданий: {Здание.ВсегоЗданий()}");
        Console.ReadKey();
    }
}
