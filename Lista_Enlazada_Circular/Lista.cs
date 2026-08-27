using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_Enlazada_Circular
{
    internal class Lista
    {
        private Nodo primero = new Nodo();
        private Nodo ultimo = new Nodo();

        public Lista()
        {
            primero = null;
            ultimo = null;
        }

        public void InsertarFinal(int valor)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = valor;

            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;

                ultimo.Siguiente = primero;
                primero.Anterior = ultimo;
            }
            else
            {
                ultimo.Siguiente = nuevo;
                nuevo.Siguiente = primero;
                primero.Anterior = nuevo;
                ultimo = nuevo;
            }
        }

        public void InsertarInicio(int valor)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = valor;

            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;

                ultimo.Siguiente = primero;
                primero.Anterior = ultimo;
            }
            else
            {
                nuevo.Anterior = ultimo;
                nuevo.Siguiente = primero;
                primero.Anterior = nuevo;
                primero = nuevo;
                ultimo.Siguiente = primero;
            }

        }

        public bool Listar(ListBox lista)
        {
            Nodo actual = primero;

            do
            {
                lista.Items.Add(actual.Dato);
                actual = actual.Siguiente;
            }
            while (actual != ultimo.Siguiente);

            return true;
        }

        public bool Buscar(int valor)
        {
            Nodo actual = primero;

            do
            {
                if (actual.Dato == valor)
                {
                    return true;
                }
            }
            while (actual != primero);

            return false;
        }
        public void Eliminar(int valor)
        {
            Nodo actual = primero;
            Nodo anterior = null;

            do
            {
                if (actual.Dato == valor)
                {
                    if (actual == primero)
                    {
                        primero = actual.Siguiente;
                        anterior = ultimo;
                        ultimo.Siguiente = primero;
                    }
                    else if (actual == ultimo)
                    {
                        ultimo = actual.Anterior;
                        anterior = ultimo;
                        ultimo.Siguiente = primero;
                    }
                    else
                    {
                        anterior.Siguiente = actual.Siguiente;
                        actual.Siguiente.Anterior = anterior;
                    }
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            while (actual != primero);
        }

        public void Modificar(int valor1, int valor2)
        {
            Nodo actual = primero;

            do
            {
                if (actual.Dato == valor1)
                {
                    actual.Dato = valor2;
                }

                actual = actual.Siguiente;
            }
            while (actual != primero);
        }
    }
}
