using AzuCakes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace AzuCakes
{
    public class InsumoRepositorio
    {
        private string rutaArchivo;
        private JsonSerializerOptions opciones = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public InsumoRepositorio(string rutaArchivo)
        {
            this.rutaArchivo = rutaArchivo;
        }

        public List<Insumo> Cargar()
        {
            if (!File.Exists(rutaArchivo))
            {
                return new List<Insumo>();
            }

            string json = File.ReadAllText(rutaArchivo);
            return JsonSerializer.Deserialize<List<Insumo>>(json, opciones) ?? new List<Insumo>();

        }

        public void Guardar(List<Insumo> insumos)
        {
            string json = JsonSerializer.Serialize(insumos, opciones);
            File.WriteAllText(rutaArchivo, json);
        }


    }
}
