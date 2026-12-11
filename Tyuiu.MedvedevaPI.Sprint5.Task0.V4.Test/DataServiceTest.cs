namespace Tyuiu.MedvedevaPI.Sprint5.Task0.V4.Test;
using Tyuiu.MedvedevaPI.Sprint5.Task0.V4.Lib;
using System.IO;
[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void CheckedExistsfile()
    {
        DataService ds = new DataService();
        string path = ds.SaveToFileTextData(2);
        FileInfo fileInfo = new FileInfo(path);
        bool fileExists = fileInfo.Exists;
        bool wait = true;
        Assert.AreEqual(wait,fileExists);

    }
}
