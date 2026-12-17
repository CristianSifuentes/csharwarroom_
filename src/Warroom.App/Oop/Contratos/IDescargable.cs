namespace Warroom.Oop.Contratos;

// Contrato del módulo de DESCARGAS: solo lo implementa lo que se entrega por link.
public interface IDescargable
{
    string GenerarLinkDescarga(string emailCliente);
}
