using System;

namespace CifradoPorSustitucion
{
    class Program
    {
      
        static string Cifrar(string texto, int desplazamiento)
        {
            string resultado = "";

            foreach (char c in texto)
            {
                if (char.IsLetter(c))
                {
                    char baseLetra = char.IsUpper(c) ? 'A' : 'a';
                    char letraCifrada = (char)((((c - baseLetra) + desplazamiento) % 26) + baseLetra);
                    resultado += letraCifrada;
                }
                else
                {
                    resultado += c; 
                }
            }

            return resultado;
        }

        
        static string Descifrar(string textoCifrado, int desplazamiento)
        {
            return Cifrar(textoCifrado, 26 - desplazamiento);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Cifrado por Sustitución ===");
            Console.Write("Ingrese una palabra o frase: ");
            string texto = Console.ReadLine();

            int desplazamiento = 3;

            string textoCifrado = Cifrar(texto, desplazamiento);
            Console.WriteLine("Texto cifrado: " + textoCifrado);

            string textoDescifrado = Descifrar(textoCifrado, desplazamiento);
            Console.WriteLine("Texto descifrado: " + textoDescifrado);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
