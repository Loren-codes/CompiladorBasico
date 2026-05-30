using System;
using System.Collections.Generic;

namespace CompiladorBasico
{
    // // Generador de código intermedio esto lo que hace es que convierte tokens en instrucciones sencillas para entender el flujo.
    public class GeneradorCodigoIntermedio
    {
        private List<string> instrucciones = new List<string>();
        private int contadorTemp = 0;

        // Aqui lo que hace es crear variables temporales para guardar resultados intermedios (t0, t1, ...).
        private string NuevoTemp()
        {
            return "t" + contadorTemp++;
        }

        public List<string> Generar(List<Token> tokens)
        {
            instrucciones.Clear();
            contadorTemp = 0;
            int i = 0;

            while (i < tokens.Count)
            {
                // Detecta declaraciones con asignación (p. ej. int x = 5).
                if (tokens[i].Tipo == TipoToken.PalabraClave &&
                   (tokens[i].Valor == "int" || tokens[i].Valor == "string" || tokens[i].Valor == "bool"))
                {
                    i++; // avanzar al identificador (saltamos el token del tipo)
                    if (i < tokens.Count && tokens[i].Tipo == TipoToken.Identificador)
                    {
                        string variable = tokens[i].Valor;
                        i++;

                        if (i < tokens.Count && tokens[i].Valor == "=")
                        {
                            i++; // pasar el '=' para leer el valor asignado
                            if (i < tokens.Count)
                            {
                                string temp = NuevoTemp();
                                instrucciones.Add($"{temp} = {tokens[i].Valor}");
                                instrucciones.Add($"{variable} = {temp}");
                                i++;
                            }
                        }
                        else
                        {
                            instrucciones.Add($"{variable} = 0  // declarada sin valor");
                        }
                    }
                }
                // Maneja asignaciones simples (x = 10)
                else if (tokens[i].Tipo == TipoToken.Identificador &&
                         i + 1 < tokens.Count && tokens[i + 1].Valor == "=")
                {
                    string variable = tokens[i].Valor;
                    i += 2; // Aqui lo que ara es vanzar sobre la variable y el '='
                    if (i < tokens.Count && tokens[i].Valor != ";")
                    {
                        string temp = NuevoTemp();
                        instrucciones.Add($"{temp} = {tokens[i].Valor}");
                        instrucciones.Add($"{variable} = {temp}");
                        i++;
                    }
                }
                // Aqui lo que hace es manejar el print (p. ej. print "hola")
                else if (tokens[i].Valor == "print")
                {
                    i++;
                    if (i < tokens.Count && tokens[i].Valor != ";")
                    {
                        instrucciones.Add($"PRINT {tokens[i].Valor}");
                        i++;
                    }
                }
                else
                {
                    i++;
                }
            }

            return instrucciones;
        }

        // Imprime el código intermedio en pantalla para revisar lo generado
        public void Mostrar()
        {
            Console.WriteLine("\n======================== CÓDIGO INTERMEDIO =====================");
            if (instrucciones.Count == 0)
            {
                Console.WriteLine("(No se encuentran las instrucciones generadas)");
            }
            else
            {
                for (int i = 0; i < instrucciones.Count; i++)
                    Console.WriteLine($"  {i + 1}: {instrucciones[i]}");
            }
            Console.WriteLine("====================================================================\n");
        }
    }
}