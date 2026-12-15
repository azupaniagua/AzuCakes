using System;
using System.Collections.Generic;
using System.Text;

namespace AzuCakes
{
    public class Receta
    {
        public string Nombre { get; set; }
        public List <Ingrediente> Ingredientes { get; set; }

        public Receta(string nombre)
        {
            Nombre = nombre;
            Ingredientes = new List<Ingrediente>();
        }

        public void Agregar(Insumo producto, decimal cantidad)
        {
            Ingredientes.Add(new Ingrediente(producto, cantidad));
        }

        public decimal CostoTotal()
        {
            decimal total = 0;
            foreach (Ingrediente ing in Ingredientes)
            {
                total += ing.Costo();
            }
            return total;
        }

    }
}
