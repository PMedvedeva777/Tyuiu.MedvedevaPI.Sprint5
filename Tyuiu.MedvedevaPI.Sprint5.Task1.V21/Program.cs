using Tyuiu.MedvedevaPI.Sprint5.Task1.V21.Lib;
namespace Tyuiu.MedvedevaPI.Sprint5.Task1.V21;

class Program
{
    static void Main(string[] args)
    {
        int startValue = -5;
        int stopValue = 5;
        DataService ds = new DataService();
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("startValue = " + startValue);
        Console.WriteLine("stopValue = " + stopValue);
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        string path = ds.SaveToFileTextData(startValue,stopValue);
        Console.WriteLine("Файл: " + path);
        Console.WriteLine("Создан!");
        Console.ReadKey();
    }
}