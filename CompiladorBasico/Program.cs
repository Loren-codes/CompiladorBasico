using System;
using System.Collections.Generic;

namespace CompiladorBasico
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║       COMPILADOR BÁSICO v1.0       ║");
            Console.WriteLine("║         Desarrollado en .NET       ║");
            Console.WriteLine("╚════════════════════════════════════╝");

            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n¿Qué deseas hacer?");
                Console.WriteLine("  1. Compilar código");
                Console.WriteLine("  2. Ver ejemplos de código válido");
                Console.WriteLine("  3. Salir");
                Console.Write("\nOpción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CompilarCodigo();
                        break;
                    case "2":
                        MostrarEjemplos();
                        break;
                    case "3":
                        continuar = false;
                        Console.WriteLine("\n¡Hasta luego!\n");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static void CompilarCodigo()
        {
            Console.WriteLine("\nEscribe tu código línea por línea.");
            Console.WriteLine("Cuando termines escribe 'FIN' y presiona Enter.\n");

            string codigo = "";
            string linea = "";

            while ((linea = Console.ReadLine()) != "FIN")
                codigo += linea + " ";

            if (string.IsNullOrWhiteSpace(codigo))
            {
                Console.WriteLine("No ingresaste código.");
                return;
            }

            Console.WriteLine("\n⚙ Iniciando compilación...\n");

            // PASO 1: Análisis Léxico
            var lexico = new AnalizadorLexico();
            var tokens = lexico.Analizar(codigo);
            lexico.MostrarTokens(tokens);

            // PASO 2: Análisis Sintáctico
            var sintactico = new AnalizadorSintactico();
            bool sintaxisOk = sintactico.Analizar(tokens);

            // PASO 3: Tabla de Símbolos + Análisis Semántico
            var tabla = new TablaSimbolos();
            var semantico = new AnalizadorSemantico(tabla);
            bool semanticaOk = semantico.Analizar(tokens);

            // PASO 4: Generación de Código Intermedio
            if (sintaxisOk && semanticaOk)
            {
                var generador = new GeneradorCodigoIntermedio();
                generador.Generar(tokens);
                generador.Mostrar();

                // PASO 5: Tabla de Símbolos final
                tabla.Mostrar();

                Console.WriteLine("✔ ¡Compilación exitosa!\n");
            }
            else
            {
                Console.WriteLine("✘ Compilación fallida. Corrige los errores e intenta de nuevo.\n");
            }
        }

        static void MostrarEjemplos()
        {
            Console.WriteLine("\n=============== EJEMPLOS DE CÓDIGO VÁLIDO ===============");
            Console.WriteLine("Puedes escribir sentencias como estas:\n");
            Console.WriteLine("  int x = 5;");
            Console.WriteLine("  string nombre = \"Maria\";");
            Console.WriteLine("  bool activo = true;");
            Console.WriteLine("  print \"Hola Mundo\";");
            Console.WriteLine("  int edad = 20;");
            Console.WriteLine("\nRecuerda: cada sentencia debe terminar en ;");
            Console.WriteLine("============================================================\n");
        }
    }
}