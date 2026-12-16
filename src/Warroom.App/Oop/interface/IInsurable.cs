// Convención .NET: interfaces = "I" + PascalCase → IInsurable (antes: Iinsurable).
// Una interfaz es un CONTRATO ("puede hacer"): quien la implementa promete tener CostoSeguro().
public interface IInsurable
{
    decimal CostoSeguro();
}
