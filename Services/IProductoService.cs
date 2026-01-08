using System.ServiceModel;

[ServiceContract]
public interface IProductoService
{
    // Operaciones de Producto
    [OperationContract]
    List<Producto> ListarProductos();

    [OperationContract]
    void InsertarProducto(Producto producto);

    [OperationContract]
    void ActualizarProducto(Producto producto);
    
    [OperationContract]
    void EliminarProducto(int id);
    
    // Operaciones de TipoProducto
    [OperationContract]
    List<TipoProducto> ListarTiposProducto();

    [OperationContract]
    TipoProducto ObtenerTipoProducto(int id);

    [OperationContract]
    void InsertarTipoProducto(TipoProducto tipoProducto);

    [OperationContract]
    void ActualizarTipoProducto(TipoProducto tipoProducto);

    [OperationContract]
    void EliminarTipoProducto(int id);
}
