using Tyuiu.MedvedevaPI.Sprint5.Task3.V12.Lib;
namespace Tyuiu.MedvedevaPI.Sprint5.Task3.V12;

class Program
{
    static void Main(string[] args)
    {
        int x = 3;
        DataService ds = new DataService();
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("x = " + x);
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        string path = ds.SaveToFileTextData(x);
        Console.WriteLine("Файл: " + path);
        Console.WriteLine("Создан!");
        Console.ReadKey();
    }
}