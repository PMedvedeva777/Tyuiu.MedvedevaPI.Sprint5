namespace Tyuiu.MedvedevaPI.Sprint5.Task3.V12.Lib;

using System.IO;
using System.Text;
using System.Reflection.Metadata.Ecma335;
using tyuiu.cources.programming.interfaces.Sprint5;

public class DataService : ISprint5Task3V12
{
    public string SaveToFileTextData(int x)
    {
        string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.bin");
        double z = (Math.Pow(x,3))/ 2 * Math.Pow((x + 5), 2);
        z = Math.Round(z, 3);
        using (BinaryWriter writer = new BinaryWriter(File.Open(path,FileMode.OpenOrCreate),Encoding.UTF8))
        {
            writer.Write(z);
        }
        return path;
    }
    
}
