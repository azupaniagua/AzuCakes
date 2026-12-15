using System;
using System.Collections.Generic;
using System.Text;

namespace AzuCakes
{
    public class Ingrediente
    {
        public Insumo Producto { get; set; }
        public decimal Cantidad { get; set; }

        public Ingrediente(Insumo producto, decimal cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
        }

        public decimal Costo()
        {
            return Producto.CostoDe(Cantidad);
        }

    }
}
