namespace VeterinariaTeChineoTuLomito.Servicios
{
    public interface IServicioBase<T>
    {
        public Task<List<T>> Get();                //obtiene todos los registros
        public Task<bool> Guardar(T entidad);      //guarda una nueva entidad
        public Task<T> Buscar(int? id);            //busca por identificador
        public Task<bool> Editar(T entidad);       //edita una entidad existente
        public Task<bool> Eliminar(int? id);       //elimina una entidad
    }
}
