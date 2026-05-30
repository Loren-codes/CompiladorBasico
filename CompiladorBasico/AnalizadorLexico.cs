using System;
using System.Collections.Generic;

namespace CompiladorBasico
{
    public enum TipoToken
    {
        PalabraClave,
        Identificador,
        Numero,
        Cadena,
        Operador,
        Puntuacion,
        Desconocido
    }

    public class Token
    {
        public TipoToken Tipo { get; set; }
        public string Valor { get; set; }

        public Token(TipoToken tipo, string valor)
        {
            Tipo = tipo;
            Valor = valor;
        }

        public override string ToString()
        {
            return $"[{Tipo,-15} : {Valor}]";
        }
    }

    public class AnalizadorLexico
    {
        private static readonly HashSet<string> PalabrasClave = new HashSet<string>
        { "int", "string", "bool", "if", "else", "while", "print", "true", "false" };

        public List<Token> Analizar(string codigo)
        {
            var tokens = new List<Token>();
            int i = 0;

            while (i < codigo.Length)
            {
                char c = codigo[i];

                if (char.IsWhiteSpace(c)) { i++; continue; }

                if (char.IsDigit(c))
                {
                    string num = "";
                    while (i < codigo.Length && (char.IsDigit(codigo[i]) || codigo[i] == '.'))
                        num += codigo[i++];
                    tokens.Add(new Token(TipoToken.Numero, num));
                    continue;
                }

                if (char.IsLetter(c) || c == '_')
                {
                    string palabra = "";
                    while (i < codigo.Length && (char.IsLetterOrDigit(codigo[i]) || codigo[i] == '_'))
                        palabra += codigo[i++];
                    var tipo = PalabrasClave.Contains(palabra) ? TipoToken.PalabraClave : TipoToken.Identificador;
                    tokens.Add(new Token(tipo, palabra));
                    continue;
                }

                if (c == '"')
                {
                    string cadena = "";
                    i++;
                    while (i < codigo.Length && codigo[i] != '"')
                        cadena += codigo[i++];
                    i++;
                    tokens.Add(new Token(TipoToken.Cadena, cadena));
                    continue;
                }

                if ("=+-*/><".Contains(c))
                {
                    tokens.Add(new Token(TipoToken.Operador, c.ToString()));
                    i++; continue;
                }

                if (";,(){}".Contains(c))
                {
                    tokens.Add(new Token(TipoToken.Puntuacion, c.ToString()));
                    i++; continue;
                }

                tokens.Add(new Token(TipoToken.Desconocido, c.ToString()));
                i++;
            }

            return tokens;
        }

        public void MostrarTokens(List<Token> tokens)
        {
            Console.WriteLine("\n=================== ANÁLISIS LÉXICO ===================");
            foreach (var t in tokens)
                Console.WriteLine(t);
            Console.WriteLine("=========================================================\n");
        }
    }
}