using System;
using System.Collections.Generic;
using System.Text;

namespace AzuCakes
{
    public class Insumo
    {
        public string Nombre { get; set; }
        public string Unidad { get; set; }
        public decimal CantidadPaquete { get; set; }
        public decimal PrecioPaquete { get; set; }
        
        public Insumo (string nombre, string unidad, decimal cantidadPaquete, decimal precioPaquete)
        {
            Nombre = nombre;
            Unidad = unidad;
            CantidadPaquete = cantidadPaquete;
            PrecioPaquete = precioPaquete;
        }

        public decimal PrecioPorUnidad()
        {
            return PrecioPaquete / CantidadPaquete;
        }

        public decimal CostoDe(decimal cantidadUsada)
        {
            return PrecioPorUnidad() * cantidadUsada;
        }
    }
}
