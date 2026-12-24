namespace Warroom.Oop.Contratos;

// Antes: IInsurable (solo Car se aseguraba, Moto no).
// Ahora: solo las OBRAS ORIGINALES se aseguran en el envío; un libro o un pincel no.
// Una clase puede implementar VARIAS interfaces, pero heredar de UNA sola clase.
public interface IAsegurable
{
    decimal CostoSeguro();
}
