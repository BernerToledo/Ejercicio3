using System;
using System.Collections.Generic;

public class Inventario
{
    private readonly Dictionary<string, int> productos = new();

    public void AgregarProducto(string nombre, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del producto no puede estar vacío.");

        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");

        if (productos.ContainsKey(nombre))
        {
            productos[nombre] += cantidad;
        }
        else
        {
            productos[nombre] = cantidad;
        }
    }

    public void RetirarProducto(string nombre, int cantidad)
    {
        if (!productos.ContainsKey(nombre))
            throw new InvalidOperationException("El producto no existe en el inventario.");

        if (cantidad <= 0)
            throw new ArgumentException("La cantidad a retirar debe ser mayor que cero.");

        if (productos[nombre] < cantidad)
            throw new InvalidOperationException("No hay suficiente cantidad para retirar.");

        productos[nombre] -= cantidad;

        if (productos[nombre] == 0)
        {
            productos.Remove(nombre); // Opcional: elimina el producto si queda en 0
        }
    }

    public void MostrarInventario()
    {
        Console.WriteLine("Inventario actual:");

        if (productos.Count == 0)
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        foreach (var producto in productos)
        {
            Console.WriteLine($"Producto: {producto.Key}, Cantidad: {producto.Value}");
        }

    }
}

