using System.Runtime.Serialization;

[DataContract(Namespace = "http://tempuri.org/")]
public class TipoProducto
{
    [DataMember(Order = 1)]
    public int Id { get; set; }
    
    [DataMember(Order = 2)]
    public string Tipo { get; set; }
    
}
