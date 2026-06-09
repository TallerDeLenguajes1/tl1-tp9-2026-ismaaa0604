using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

class Archivos
{
    public string Nombre {get; set;}
    public double Tamaño {get; set;}
    public DateTime FechaModificacion {get; set;}
    public Archivos(string nombre, double tamaño, DateTime fechaModificacion)
    {
        Nombre = nombre;
        Tamaño = tamaño;
        FechaModificacion = fechaModificacion;
    }
    public override string ToString()
    {
        return $"Nombre: {Nombre}, Tamaño: {Tamaño}, Fecha de modificacion: {FechaModificacion} \n";
    }
}