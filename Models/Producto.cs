using System.Runtime.Serialization;

[DataContract(Namespace = "http://tempuri.org/")]
public class Producto
{
    [DataMember(Order = 1)]
    public int Id { get; set; }
    
    [DataMember(Order = 2)]
    public int IdTipo { get; set; }
    
    [DataMember(Order = 3)]
    public string Descripcion { get; set; }
    
    [DataMember(Order = 4)]
    public double Valor { get; set; }
    
    [DataMember(Order = 5)]
    public double Costo { get; set; }
    
    // Propiedad de navegación (no se serializa en SOAP)
    public TipoProducto? TipoProducto { get; set; }
}
