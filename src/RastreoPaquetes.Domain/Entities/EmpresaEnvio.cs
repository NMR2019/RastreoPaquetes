namespace RastreoPaquetes.Domain.Entities;

public class EmpresaEnvio
{
    public EmpresaEnvio(string nombre, string codigo)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la empresa es obligatorio", nameof(nombre));
        
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El codigo de la empresa es obligatorio", nameof(codigo));

        Nombre = nombre.Trim();
        Codigo = codigo.Trim().ToUpperInvariant();
        Activa = true;
    }

    public int Id {get; private set;}
    public string Nombre {get; private set;} = string.Empty;
    public string Codigo {get; private set;} = string.Empty;
    public bool Activa {get; private set;} 
    
    public ICollection<Paquete> Paquetes {get; private set;} = new List<Paquete>();
}