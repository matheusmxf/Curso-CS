using System;
using Course.Entities;
using System.Globalization;
using System.IO;

namespace Course
{
    class Program
    {
    public static void Main(string[] args)
        {
        System.Console.WriteLine("Enter file full path: ");
        string sourceFilePath = Console.ReadLine()!;

        try
            {
                string[] lines = File.ReadAllLines(sourceFilePath);

                string? sourceFolderPath = Path.GetDirectoryName(sourceFilePath);
                string targetFolderPath = sourceFolderPath + @"/out";
                string targetFilepth = targetFolderPath + @"/summari.csv";

                Directory.CreateDirectory(targetFolderPath);

                using (StreamWriter sw = File.AppendText(targetFilepth))
                {
                    foreach (string line in lines)
                    {
                        string[] fields = line.Split(',');
                        string name = fields[0];
                        double price = double.Parse(fields[1], CultureInfo.InvariantCulture);
                        int quantity = int.Parse(fields[2]);

                        Product prod = new Product(name, price, quantity);

                        sw.WriteLine(prod.Name + "," + prod.Total().ToString("F2", CultureInfo.InvariantCulture));
                    }
                }
            }
            catch (IOException e)
            {
                System.Console.WriteLine("An error occurred ");
                System.Console.WriteLine(e.Message);
            }
        }
    }
}