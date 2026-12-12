namespace Tyuiu.MedvedevaPI.Sprint5.Task4.V30;
using Tyuiu.MedvedevaPI.Sprint5.Task4.V30.Lib;

    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsfile()
    {
        string path = @"C:\Users\Пользователь\Downloads\DataSprint5\InPutDataFileTask4V30.txt";
        DataService ds = new DataService();
       
        FileInfo fileInfo = new FileInfo(path);
        bool fileExists = fileInfo.Exists;
        bool wait = true;
        Assert.AreEqual(wait, fileExists);

    }
}

