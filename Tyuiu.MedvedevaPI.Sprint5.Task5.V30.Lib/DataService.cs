
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MedvedevaPI.Sprint5.Task5.V30.Lib
{
    public class DataService : ISprint5Task5V30
    {
        public double LoadFromDataFile(string path)
        {
            // 1. Читаем весь текст из файла одной строкой
            string text = File.ReadAllText(path);

            // 2. Упрощаем текст: меняем переносы строк и табуляции на обычные пробелы
            text = text.Replace('\n', ' ').Replace('\r', ' ').Replace('\t', ' ');

            // 3. Делим текст на отдельные слова (числа), убирая пустые места
            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            int maxPrime = 0;

            // 4. Проходимся по каждому слову
            foreach (string word in words)
            {
                // Меняем точку на запятую (чтобы программа не падала, как в прошлой задаче)
                string cleanWord = word.Replace('.', ',');

                // Пытаемся превратить слово в дробное число
                if (double.TryParse(cleanWord, out double number))
                {
                    // Округляем до 3 знаков (как просят в задании)
                    number = Math.Round(number, 3);

                    // Проверяем: если после запятой нули (например, 13,000), то это целое число
                    if (number % 1 == 0)
                    {
                        int intNum = (int)number;

                        // Если число простое и больше того, что мы уже нашли — запоминаем его
                        if (IsPrime(intNum) && intNum > maxPrime)
                        {
                            maxPrime = intNum;
                        }
                    }
                }
            }

            return maxPrime;
        }
        private bool IsPrime(int n)
        {
            if (n <= 1) return false;
            for (int i=2;i<n;i++)
            {
                if (n % i == 0) return false;

            }
            return true;
        }
        
    }
}