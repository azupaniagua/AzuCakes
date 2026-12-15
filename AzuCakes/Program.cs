using AzuCakes;

Insumo harina = new Insumo("Harina", "gr", 1000, 1800);
Insumo huevo = new Insumo("Huevo", "unidad", 1, 300);
Insumo azucar = new Insumo("Azucar", "gr", 1000, 1500);

Receta bizcochuelo = new Receta("Bizcochuelo de vainilla");
bizcochuelo.Agregar(huevo, 4);
bizcochuelo.Agregar(azucar, 300);
bizcochuelo.Agregar(harina, 300);

Console.WriteLine($"{bizcochuelo.Nombre}: {bizcochuelo.CostoTotal()}");

foreach (Ingrediente ing in bizcochuelo.Ingredientes)
{
    Console.WriteLine($"-{ing.Producto.Nombre}:{ing.Cantidad} {ing.Producto.Unidad} = {ing.Costo()} ");
}