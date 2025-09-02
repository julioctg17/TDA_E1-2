using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDA_E1_2
{
    internal class Cola
    {
        private string[] elementos;
        private int frente;
        private int fin;
        private int max;

        public Cola(int tamaño)
        {
            max = tamaño;
            elementos = new string[max];
            frente = -1;
            fin = -1;
        }

        public bool EstaVacia()
        {
            return frente == -1;
        }

        public bool EstaLlena()
        {
            return (fin + 1) % max == frente;
        }

        public void Encolar(string dato)
        {
            if (EstaLlena())
                throw new InvalidOperationException("La fila está llena");

            if (EstaVacia())
            {
                frente = 0;
                fin = 0;
                elementos[fin] = dato;
            }
            else
            {
                fin = (fin + 1) % max;
                elementos[fin] = dato;
            }
        }

        public string Desencolar()
        {
            if (EstaVacia())
                throw new InvalidOperationException("No hay clientes en la fila");

            string dato = elementos[frente];

            if (frente == fin)
            {
                frente = -1;
                fin = -1;
            }
            else
            {
                frente = (frente + 1) % max;
            }

            return dato;
        }

        public string Peek()
        {
            if (EstaVacia())
                throw new InvalidOperationException("No hay clientes en la fila");
            return elementos[frente];
        }

        public string MostrarCola()
        {
            if (EstaVacia()) return "Fila vacía";

            string resultado = "";
            int i = frente;
            while (true)
            {
                resultado += elementos[i] + " | ";
                if (i == fin) break;
                i = (i + 1) % max;
            }
            return resultado.Trim();
        }
    }
}
