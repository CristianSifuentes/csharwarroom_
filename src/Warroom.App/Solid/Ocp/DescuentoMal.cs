namespace Warroom.Solid.Ocp;

// ❌ VIOLA OCP: cada promoción nueva = EDITAR este método.
//
// Escenario real: es 10 de noviembre, el Buen Fin arranca el 13. Marketing pide la promo.
// Para lanzarla editas el método que calcula TODOS los precios de la tienda.
// Un error de dedo aquí rompe también los precios VIP/Premium → REGRESIÓN
// (algo que ya funcionaba deja de funcionar) justo en los días de más ventas.
// Por eso muchas tiendas "congelan" el código en temporada alta.
public class DescuentoMal
{
    public decimal Aplicar(decimal subtotal, string tipoCliente, DateTime fecha)
    {
        switch (tipoCliente)
        {
            case "Premium":     return subtotal * 0.95m;
            case "Corporativo": return subtotal * 0.90m;
            case "VIP":         return subtotal * 0.85m;
            // case "BUENFIN": ...  ← para agregarlo hay que TOCAR lo que ya vende
            default:            return subtotal;
        }
    }
}
