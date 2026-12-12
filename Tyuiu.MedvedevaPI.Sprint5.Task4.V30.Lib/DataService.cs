namespace Tyuiu.MedvedevaPI.Sprint5.Task4.V30.Lib;

using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

public class DataService : ISprint5Task4V30
{
    public double LoadFromDataFile(string path)
    {
        string strX = File.ReadAllText(path);
        double x = Convert.ToDouble(strX.Replace('.',','));
        double res = (Math.Pow(x, 3) - Math.Tan(x)) + 2.03 * x;
        return Math.Round(res, 3);

    }
}
