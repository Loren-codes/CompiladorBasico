using System;
using System.Collections.Generic;

namespace CompiladorBasico
{
    // Aqui la tabla de Símbolos lo que hace es guardar todas las variables declaradas
    public class TablaSimbolos
    {
        // Diccionario, donde la clave es el nombre de la variable y el valor es su tipo de dato
        private Dictionary<string, string> simbolos = new Dictionary<string, string>();

        //  Añade una variable a la tabla si aún no existe.
        public bool Agregar(string nombre, string tipo)
        {
            if (simbolos.ContainsKey(nombre))
                return false; // Si la variable ya existe, no se puede duplicar o agregar
            simbolos[nombre] = tipo;
            return true;
        }

        // Devuelve true si la variable ya está registrada en la tabla.
        public bool Existe(string nombre)
        {
            return simbolos.ContainsKey(nombre);
        }

        //  Devuelve el tipo asociado a una variable, o null si no existe.
        public string ObtenerTipo(string nombre)
        {
            return simbolos.ContainsKey(nombre) ? simbolos[nombre] : null;
        }

        // Imprime la tabla de símbolos en consola en formato tabular.
        public void Mostrar()
        {
            Console.WriteLine("\n===== TABLA DE SÍMBOLOS =====");
            if (simbolos.Count == 0)
            {
                Console.WriteLine("(vacía)");
                return;
            }
            Console.WriteLine($"{"Variable",-15} {"Tipo",-10}");
            Console.WriteLine(new string('-', 25));
            foreach (var s in simbolos)
                Console.WriteLine($"{s.Key,-15} {s.Value,-10}");
            Console.WriteLine("=============================\n");
        }
    }
}