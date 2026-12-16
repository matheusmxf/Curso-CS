using System;
using System.IO;

namespace Arquivos
{
    class File1
    {
        public static void Main2(string[] args)
        {
            string path = @"/Users/Matheus/Curso C#/TrabalhandoComArquivos/File1.txt";
            FileStream fs = null! ;
            StreamReader sr = null!;
            try
            {
                //fs = new FileStream(path, FileMode.Open);
                //sr = new StreamReader(fs);
                sr = File.OpenText(path);
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine()!;
                    System.Console.WriteLine(line);
                }
                
            }
            catch (IOException e)
            {
                System.Console.WriteLine("An error acurred ");
                System.Console.WriteLine(e.Message);
            }
            finally
            {
                if (sr != null) sr.Close();
                if (fs != null) fs.Close();
            }
        }
    }
}