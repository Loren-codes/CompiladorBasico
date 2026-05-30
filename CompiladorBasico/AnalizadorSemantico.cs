using System;
using System.Collections.Generic;

namespace CompiladorBasico
{
    // El Analizador Semántico aki lo que va hacer es verifica que el código tenga sentido más lógico
    public class AnalizadorSemantico
    {
        private TablaSimbolos tabla;
        public List<string> Errores = new List<string>();

        public AnalizadorSemantico(TablaSimbolos tablaSimbolos)
        {
            tabla = tablaSimbolos;
        }

        public bool Analizar(List<Token> tokens)
        {
            Errores.Clear();
            int i = 0;

            Console.WriteLine("\n============================ ANÁLISIS SEMÁNTICO =========================");

            while (i < tokens.Count)
            {
                // Vamos a realizar la declaración de variable: int x = 5;
                if (tokens[i].Tipo == TipoToken.PalabraClave &&
                   (tokens[i].Valor == "int" || tokens[i].Valor == "string" || tokens[i].Valor == "bool"))
                {
                    string tipo = tokens[i].Valor;
                    i++;

                    if (i < tokens.Count && tokens[i].Tipo == TipoToken.Identificador)
                    {
                        string nombre = tokens[i].Valor;
                        i++;

                        // Aquí lo que vamos hacer es verificar que no esté duplicada
                        if (!tabla.Agregar(nombre, tipo))
                            Errores.Add($"Variable '{nombre}' ya fue declarada anteriormente.");

                        // De igual manera aremos aquerificar compatibilidad de tipos
                        if (i < tokens.Count && tokens[i].Valor == "=")
                        {
                            i++; // saltar =
                            if (i < tokens.Count)
                            {
                                var valorToken = tokens[i];
                                if (tipo == "int" && valorToken.Tipo != TipoToken.Numero)
                                    Errores.Add($"Tipo incompatible: '{nombre}' es int pero se asignó '{valorToken.Valor}'.");
                                else if (tipo == "string" && valorToken.Tipo != TipoToken.Cadena)
                                    Errores.Add($"Tipo incompatible: '{nombre}' es string pero se asignó '{valorToken.Valor}'.");
                                else if (tipo == "bool" && valorToken.Valor != "true" && valorToken.Valor != "false")
                                    Errores.Add($"Tipo incompatible: '{nombre}' es bool pero se asignó '{valorToken.Valor}'.");
                                i++;
                            }
                        }
                    }
                }
                // Uso de variable no declarada
                else if (tokens[i].Tipo == TipoToken.Identificador)
                {
                    string nombre = tokens[i].Valor;
                    if (!tabla.Existe(nombre))
                        Errores.Add($"Variable '{nombre}' usada sin ser declarada.");
                    i++;
                }
                else
                {
                    i++;
                }
            }

            if (Errores.Count == 0)
            {
                Console.WriteLine("✔ Semántica correcta. No se encontraron errores muy bien hecho.");
                Console.WriteLine("===============================================================\n");
                return true;
            }
            else
            {
                foreach (var e in Errores)
                    Console.WriteLine("✘ Error semántico, eh esta mal en algo: " + e);
                Console.WriteLine("===============================================================\n");
                return false;
            }
        }
    }
}
