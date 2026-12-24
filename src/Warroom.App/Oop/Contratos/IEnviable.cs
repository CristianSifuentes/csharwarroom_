namespace Warroom.Oop.Contratos;

// CONTRATO ("puede hacer"): todo lo que viaja en una caja hasta el cliente.
// Lo usa el módulo de LOGÍSTICA (paquetería) — y solo necesita esto.
public interface IEnviable
{
    decimal CalcularEnvio(int cantidad);
}
