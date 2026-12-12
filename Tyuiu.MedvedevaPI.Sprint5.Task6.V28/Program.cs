using Tyuiu.MedvedevaPI.Sprint5.Task6.V28.Lib;
namespace Tyuiu.MedvedevaPI.Sprint5.Task6.V28;

class Program
{
    static void Main(string[] args)
    {
        int x = 2;
        DataService ds = new DataService();
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        string path = @"InPutDataFileTask6V28.txt";
        Console.WriteLine("Данные находятся в файле: " + path);
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        double res = ds.LoadFromDataFile(path);

        Console.WriteLine( res);

        Console.ReadKey();
    }
}