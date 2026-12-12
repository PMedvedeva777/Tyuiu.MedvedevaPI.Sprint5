using Tyuiu.MedvedevaPI.Sprint5.Task4.V30.Lib;
namespace Tyuiu.MedvedevaPI.Sprint5.Task4.V30;

class Program
{
    static void Main(string[] args)
    {
        int x = 2;
        DataService ds = new DataService();
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        string path = @"InPutDataFileTask4V30.txt";
        Console.WriteLine("Данные находятся в файле: " + path);
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        double res = ds.LoadFromDataFile(path);

        Console.WriteLine(res);
        
        Console.ReadKey();
    }
}