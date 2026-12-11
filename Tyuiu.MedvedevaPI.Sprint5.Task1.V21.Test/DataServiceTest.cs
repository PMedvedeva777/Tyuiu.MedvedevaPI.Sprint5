namespace Tyuiu.MedvedevaPI.Sprint5.Task1.V21.Test;

using Tyuiu.MedvedevaPI.Sprint5.Task1.V21.Lib;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void CheckedExistsfile()
    {
        DataService ds = new DataService();
        int startValue = -5;
        int stopValue = 5;
        string path = ds.SaveToFileTextData(startValue,stopValue);
        FileInfo fileInfo = new FileInfo(path);
        bool fileExists = fileInfo.Exists;
        bool wait = true;
        Assert.AreEqual(wait, fileExists);

    }
}
