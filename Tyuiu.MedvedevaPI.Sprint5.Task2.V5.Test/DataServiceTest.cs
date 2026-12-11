namespace Tyuiu.MedvedevaPI.Sprint5.Task2.V5.Test;

using Microsoft.ApplicationInsights;
using Microsoft.Testing.Platform.Extensions.Messages;
using Tyuiu.MedvedevaPI.Sprint5.Task2.V5.Lib;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void CheckedExistsfile()
    {
        DataService ds = new DataService();
        int[,] testmatrix =
        {
            {9, 6, 6 },
            {8,7,2 },
            {1,7,8 }
        };
        string path = ds.SaveToFileTextData(testmatrix);
        FileInfo fileInfo = new FileInfo(path);
        bool fileExists = fileInfo.Exists;
        string[] lines = File.ReadAllLines(path);
        
        Assert.AreEqual("0;6;6",lines[0]);
        Assert.AreEqual("8;0;2", lines[1]);
        Assert.AreEqual("0;0;8", lines[2]);

    }
}