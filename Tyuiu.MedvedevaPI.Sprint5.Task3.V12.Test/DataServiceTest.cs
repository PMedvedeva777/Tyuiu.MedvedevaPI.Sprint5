namespace Tyuiu.MedvedevaPI.Sprint5.Task3.V12.Test;

using Tyuiu.MedvedevaPI.Sprint5.Task3.V12.Lib;
using System.IO;
[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void CheckedExistsfile()
    {
        DataService ds = new DataService();
        string path = ds.SaveToFileTextData(3);
        FileInfo fileInfo = new FileInfo(path);
        bool fileExists = fileInfo.Exists;
        bool wait = true;
        Assert.AreEqual(wait, fileExists);

    }
}