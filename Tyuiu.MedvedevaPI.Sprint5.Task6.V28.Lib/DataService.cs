
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MedvedevaPI.Sprint5.Task6.V28.Lib
{
    public class DataService : ISprint5Task6V28
    {
        public int LoadFromDataFile(string path)
        {
            
            string text = File.ReadAllText(path);

            
            string[] words = text.Split(' ');

            int count = 0;

           
            foreach (string word in words)
            {
                
                if (word.Length == 4 && int.TryParse(word, out _))
                {
                    count++;
                }
            }

            return count;
        }
    }
}