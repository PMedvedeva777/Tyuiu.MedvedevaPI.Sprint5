namespace Tyuiu.MedvedevaPI.Sprint5.Task1.V21.Lib;

using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

public class DataService : ISprint5Task1V21
{
    public string SaveToFileTextData(int startValue, int stopValue)
    {
        string path = Path.Combine(Path.GetTempPath(),"OutPutFileTask1.txt");
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        for (int x = startValue; x <= stopValue; x++)
        {
            double y = 0;
            double denominator = Math.Cos(x) - 2 * x;
            if (denominator == 0)
            {
                y = 0; 
            }
            else
            {
                y = (2 * x - 3) / denominator + 5 * x - Math.Sin(x);
            }
            y = Math.Round(y, 2);
            string line = $"{y}\n" + Environment.NewLine;
            File.AppendAllText(path, line);

            Console.WriteLine(line.Trim());
        }

        return path;
    }
}

