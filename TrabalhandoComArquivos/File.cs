using System;
using System.IO;

//string caminho = "/Users/Matheus/Documents/";

// Pega a pasta base do usuário atual (No Mac: /Users/Usuario | No Win: C:\Users\Usuario)
//string pastaUsuario = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
//System.Console.WriteLine(pastaUsuario);

// Junta com a subpasta desejada e o arquivo
// string caminhoCompletoOrigem = Path.Combine(pastaUsuario, "Curso C#", "TrabalhandoComArquivos", "teste.txt");
//string caminhoCompletoDestino = Path.Combine(pastaUsuario, "Curso C#", "TrabalhandoComArquivos", "testeDestino.txt");

namespace Arquivos
{
    class Program
    {
        public static void Main1 (string[] args)
        {
            
        
string _caminhoCompletoOrigem = "/Users/Matheus/Curso C#/TrabalhandoComArquivos/teste.txt";
string _caminhoCompletoDestino = "/Users/Matheus/Curso C#/TrabalhandoComArquivos/temp/testeDestino.txt";

// string _caminhoCompletoOrigem = @"teste.txt";
// string _caminhoCompletoDestino = @"temp/testeDestino.txt";



try
{
    FileInfo fileInfo = new FileInfo(_caminhoCompletoOrigem);
    fileInfo.CopyTo(_caminhoCompletoDestino);
    string[] lines = File.ReadAllLines(_caminhoCompletoOrigem);
    foreach (string line in lines)
    {
        System.Console.WriteLine(lines);
    }
        
}
catch (IOException ex)
{
        //throw new IOException(ex.Message);

    System.Console.WriteLine(ex.Message);
    System.Console.WriteLine("Arquivo nao copiado!");
    
            }  
        }
    }
}







