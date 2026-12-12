
using System.IO;
using Tyuiu.MedvedevaPI.Sprint5.Task6.V28.Lib;

namespace Tyuiu.MedvedevaPI.Sprint5.Task6.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            
            string path = Path.GetTempFileName();

            
            File.WriteAllText(path, "Привет 1234 мир 5678 и 999");

            int res = ds.LoadFromDataFile(path);
            int wait = 2; 

            Assert.AreEqual(wait, res);
        }

       
        [TestMethod]
        public void CheckedExistsFile()
        {
            
            string path = @"C:\Users\Пользователь\source\repos\Tyuiu.MedvedevaPI.Sprint5\Tyuiu.MedvedevaPI.Sprint5.Task6.V28\bin\Debug\net8.0\InPutDataFileTask6V28.txt";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}