using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulador_cafeteria
{
    internal class Bebida
    {
        // Atributos privados
        private string nombre;
        private string tamaño;
        private float precio;

        // Constructor
        public Bebida(string nombre, string tamaño, float precio)
        {
            this.nombre = nombre;
            this.tamaño = tamaño;
            this.precio = precio;
        }

        // Método Preparar
        public string Preparar()
        {
            return "Preparando un " + nombre + " tamaño " + tamaño + "...";
        }

        // Método para aplicar descuento
        public void AplicarDescuento(float porcentaje)
        {
            float descuento = precio * (porcentaje / 100);
            precio = precio - descuento;
        }

        // Método MostrarDescripcion
        public string MostrarDescripcion()
        {
            return "Esto es un " + nombre +" de tamaño " + tamaño +" con un costo de $" + precio;
        }
    }
}
