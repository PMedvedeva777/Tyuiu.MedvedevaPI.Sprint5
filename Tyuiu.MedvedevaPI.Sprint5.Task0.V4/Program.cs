using Tyuiu.MedvedevaPI.Sprint5.Task0.V4.Lib;
namespace Tyuiu.MedvedevaPI.Sprint5.Task0.V4;
class Program
{
    static void Main(string[] args)
    {
        int x = 2;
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
     
        Console.WriteLine($"Файл: {path}");
        if (File.Exists(path))
        {
            Console.WriteLine("ПРОВЕРКА:Файл физически существует на диске");

        }
        else
        {
            Console.WriteLine("Проверка:файла блять нет");
        }
        Console.ReadKey();
    }
}