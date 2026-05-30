using System;
using System.Collections.Generic;

namespace CompiladorBasico
{
    // Aquí el Analizador Sintáctico lo que va hacer es verificar que el código tenga pues una estructura correcta
    public class AnalizadorSintactico
    {
        private List<Token> tokens;
        private int posicion;
        public List<string> Errores = new List<string>();

        private Token TokenActual => posicion < tokens.Count ? tokens[posicion] : null;

        public bool Analizar(List<Token> listaTokens)
        {
            tokens = listaTokens;
            posicion = 0;
            Errores.Clear();

            Console.WriteLine("\n============================ ANÁLISIS SINTÁCTICO =========================");

            while (posicion < tokens.Count)
            {
                if (!AnalizarSentencia())
                    posicion++;
            }

            if (Errores.Count == 0)
            {
                Console.WriteLine("✔ Sintaxis correcta. No se encontraron errores asi que no te preocupes.");
                Console.WriteLine("==========================================================================\n");
                return true;
            }
            else
            {
                foreach (var e in Errores)
                    Console.WriteLine("✘ Error sintáctico, como que algo no cuadra estamos mal: " + e);
                Console.WriteLine("==========================================================================\n");
                return false;
            }
        }

        private bool AnalizarSentencia()
        {
            // Ahora vamos a realizar la declaración: int x = 5;
            if (TokenActual?.Tipo == TipoToken.PalabraClave &&
               (TokenActual.Valor == "int" || TokenActual.Valor == "string" || TokenActual.Valor == "bool"))
            {
                posicion++; // Lo que aremos aquí es saltar tipo

                if (TokenActual?.Tipo != TipoToken.Identificador)
                {
                    Errores.Add("Se esperaba un nombre de variable después del tipo.");
                    return false;
                }
                posicion++; // Lo que aremos aquí es saltar identificador

                if (TokenActual?.Valor == "=")
                {
                    posicion++; // Lo que aremos aquí es saltar =
                    if (TokenActual == null)
                    {
                        Errores.Add("Se esperaba un valor después de '='.");
                        return false;
                    }
                    posicion++; // Lo que aremos aquí es saltar valor
                }

                if (TokenActual?.Valor != ";")
                {
                    Errores.Add("Se esperaba ';' al final de la declaración.");
                    return false;
                }
                posicion++;
                return true;
            }

            // Ahora vamos a realizar la declaración: print "hola";
            if (TokenActual?.Valor == "print")
            {
                posicion++;
                if (TokenActual == null)
                {
                    Errores.Add("Se esperaba un valor después de 'print'.");
                    return false;
                }
                posicion++;
                if (TokenActual?.Valor != ";")
                {
                    Errores.Add("Se esperaba ';' después de print.");
                    return false;
                }
                posicion++;
                return true;
            }

            // Aquí vamos a realizar una asignación: x = 5;
            if (TokenActual?.Tipo == TipoToken.Identificador)
            {
                posicion++;
                if (TokenActual?.Valor == "=")
                {
                    posicion++;
                    if (TokenActual == null)
                    {
                        Errores.Add("Se esperaba un valor después de '='.");
                        return false;
                    }
                    posicion++;
                    if (TokenActual?.Valor != ";")
                    {
                        Errores.Add("Se esperaba ';' al final.");
                        return false;
                    }
                    posicion++;
                    return true;
                }
            }

            return true;
        }
    }
}