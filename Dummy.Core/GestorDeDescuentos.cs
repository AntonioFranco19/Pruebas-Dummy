namespace Dummy.Core;

public class GestorDeDescuentos
{
    public decimal CalcularDescuento(Producto producto, Cliente cliente) {
// Validación (Guard Clause)
        if (producto == null || cliente == null)
            throw new ArgumentNullException();
// REGLA DE NEGOCIO QUE QUEREMOS PROBAR:
// Solo nos importa el precio del producto.
        if (producto.Precio > 100)
        {
            return producto.Precio * 0.10m; // 10%
        }
// Aquí podría haber lógica que SÍ use al cliente,
// pero en el test de arriba no llegaremos a esta parte.
        if (cliente.EsVip) return 5m;
        return 0m;
    }
}