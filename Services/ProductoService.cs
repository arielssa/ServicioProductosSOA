using System.Collections.Generic;
using System.Linq;

public class ProductoService : IProductoService{
    private readonly AppDbContext _context;
    public ProductoService(AppDbContext context){
        _context = context;
    }
    public List<Producto> ListarProductos()
    {
        return _context.Productos.ToList();
    }

    public void InsertarProducto(Producto producto)
    {
        // Validar que los campos requeridos no sean nulos o vacíos
        if (string.IsNullOrWhiteSpace(producto.Descripcion))
            throw new ArgumentException("La descripción es requerida");
        if (string.IsNullOrWhiteSpace(producto.Costo.ToString()))
            throw new ArgumentException("El costo es requerido");
        if (string.IsNullOrWhiteSpace(producto.Valor.ToString()))
            throw new ArgumentException("El valor es requerido");
        if (producto.IdTipo <= 0)
            throw new ArgumentException("El tipo de producto es requerido");
        
        // Validar que el tipo de producto existe
        var tipoProducto = _context.TipoProductos.Find(producto.IdTipo);
        if (tipoProducto == null)
            throw new ArgumentException("El tipo de producto no existe");
            
        _context.Productos.Add(producto);
        _context.SaveChanges();
    }
    
    public void ActualizarProducto(Producto producto){
        var existingProducto = _context.Productos.Find(producto.Id);
        if (existingProducto != null)
        {
            // Validar que el tipo de producto existe si se está actualizando
            if (producto.IdTipo > 0)
            {
                var tipoProducto = _context.TipoProductos.Find(producto.IdTipo);
                if (tipoProducto == null)
                    throw new ArgumentException("El tipo de producto no existe");
                    
                existingProducto.IdTipo = producto.IdTipo;
            }
            
            existingProducto.Descripcion = producto.Descripcion;
            existingProducto.Costo = producto.Costo;
            existingProducto.Valor = producto.Valor;
            _context.SaveChanges();
        } else {
            throw new KeyNotFoundException("Producto no encontrado");
        }
    }

    public void EliminarProducto(int id){
        var producto = _context.Productos.Find(id);
        if (producto != null)
        {
            _context.Productos.Remove(producto);
            _context.SaveChanges();
        } else {
            throw new KeyNotFoundException("Producto no encontrado");
        }
    }
    
    // Métodos de TipoProducto
    public List<TipoProducto> ListarTiposProducto()
    {
        return _context.TipoProductos.ToList();
    }
    
    public TipoProducto ObtenerTipoProducto(int id)
    {
        var tipoProducto = _context.TipoProductos.Find(id);
        if (tipoProducto == null)
            throw new KeyNotFoundException("Tipo de producto no encontrado");
            
        return tipoProducto;
    }
    
    public void InsertarTipoProducto(TipoProducto tipoProducto)
    {
        // Validar que los campos requeridos no sean nulos o vacíos
        if (string.IsNullOrWhiteSpace(tipoProducto.Tipo))
            throw new ArgumentException("El tipo es requerido");
        
        // Validar que no exista un tipo con el mismo nombre
        var existe = _context.TipoProductos.Any(t => t.Tipo.ToLower() == tipoProducto.Tipo.ToLower());
        if (existe)
            throw new ArgumentException("Ya existe un tipo de producto con ese nombre");
            
        _context.TipoProductos.Add(tipoProducto);
        _context.SaveChanges();
    }
    
    public void ActualizarTipoProducto(TipoProducto tipoProducto)
    {
        var existingTipoProducto = _context.TipoProductos.Find(tipoProducto.Id);
        if (existingTipoProducto == null)
            throw new KeyNotFoundException("Tipo de producto no encontrado");
        
        // Validar que el tipo no esté vacío
        if (string.IsNullOrWhiteSpace(tipoProducto.Tipo))
            throw new ArgumentException("El tipo es requerido");
        
        // Validar que no exista otro tipo con el mismo nombre
        var existe = _context.TipoProductos.Any(t => 
            t.Tipo.ToLower() == tipoProducto.Tipo.ToLower() && t.Id != tipoProducto.Id);
        if (existe)
            throw new ArgumentException("Ya existe un tipo de producto con ese nombre");
        
        existingTipoProducto.Tipo = tipoProducto.Tipo;
        _context.SaveChanges();
    }
    
    public void EliminarTipoProducto(int id)
    {
        var tipoProducto = _context.TipoProductos.Find(id);
        if (tipoProducto == null)
            throw new KeyNotFoundException("Tipo de producto no encontrado");
        
        // Validar que no haya productos asociados a este tipo
        var tieneProductos = _context.Productos.Any(p => p.IdTipo == id);
        if (tieneProductos)
            throw new InvalidOperationException("No se puede eliminar el tipo de producto porque tiene productos asociados");
        
        _context.TipoProductos.Remove(tipoProducto);
        _context.SaveChanges();
    }
}
