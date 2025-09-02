using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1._2TDA
{
    public class Cola
    {
        private string[] elementos;
        private int frente;
        private int final;
        private int cantidad;

        public Cola(int capacidad)
        {
            elementos = new string[capacidad];
            frente = 0;
            final = -1;
            cantidad = 0;
        }

        public bool EstaVacia()
        {
            return cantidad == 0;
        }

        public bool EstaLlena()
        {
            return cantidad == elementos.Length;
        }

        public void Encolar(string alumno)
        {
            if (EstaLlena())
                throw new InvalidOperationException("La fila de alumnos está llena.");

            final = (final + 1) % elementos.Length;
            elementos[final] = alumno;
            cantidad++;
        }

        public string Desencolar()
        {
            if (EstaVacia())
                throw new InvalidOperationException("No hay alumnos en la fila.");

            string alumno = elementos[frente];
            frente = (frente + 1) % elementos.Length;
            cantidad--;
            return alumno;
        }

        public string Peek()
        {
            if (EstaVacia())
                throw new InvalidOperationException("No hay alumnos en la fila.");

            return elementos[frente];
        }

        public string MostrarCola()
        {
            if (EstaVacia()) return "[Vacía]";

            string result = "";
            for (int i = 0; i < cantidad; i++)
            {
                result += elementos[(frente + i) % elementos.Length] + "  ";
            }
            return result.Trim();
        }
    }
}
