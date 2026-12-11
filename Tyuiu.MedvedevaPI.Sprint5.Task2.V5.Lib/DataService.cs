
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MedvedevaPI.Sprint5.Task2.V5.Lib
{
    public class DataService : ISprint5Task2V5
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

            
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            
            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                string[] rowElements = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    
                    if (matrix[i, j] % 2 != 0)
                    {
                        matrix[i, j] = 0; 
                    }
                    
                    rowElements[j] = matrix[i, j].ToString();
                }
                
                lines[i] = string.Join(";", rowElements);
            }

            
            File.WriteAllLines(path, lines);

            return path;
        }
    }
}