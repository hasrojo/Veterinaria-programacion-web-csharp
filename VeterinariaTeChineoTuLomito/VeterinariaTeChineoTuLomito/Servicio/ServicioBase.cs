using Newtonsoft.Json;
using System.Text;

namespace VeterinariaTeChineoTuLomito.Servicios
{
  
    ///clase genérica que maneja la comunicación con el api
    ///sirve como base para todos los servicios como cliente, mascota, procedimiento, etc.
  
    public class ServicioBase<T> : IServicioBase<T>
    {
        ///url base del api (donde está publicado el proyecto webapi)
        protected readonly string _baseurl;

        ///constructor que inicializa la dirección base del api
        ///esta dirección se obtiene del launchSettings.json del proyecto webapi
        public ServicioBase()
        {
            _baseurl = "http://localhost:5006/";
        }

        ///obtiene la lista completa de registros desde el api
        ///usa el nombre del modelo (por ejemplo Cliente) para armar la ruta: api/Clientes
        public async Task<List<T>> Get()
        {
            List<T> lista = new List<T>();

            try
            {
                //crea un cliente http para conectarse al api
                var cliente = new HttpClient();
                cliente.BaseAddress = new Uri(_baseurl);

                //envía la solicitud get al api
                var response = await cliente.GetAsync($"api/{typeof(T).Name}s");

                //si la respuesta fue exitosa, deserializa el json a lista
                if (response.IsSuccessStatusCode)
                {
                    var json_respuesta = await response.Content.ReadAsStringAsync();
                    var resultado = JsonConvert.DeserializeObject<List<T>>(json_respuesta);
                    lista = resultado;
                }
            }
            catch
            {
                //si ocurre un error retorna la lista vacía
                lista = new List<T>();
            }

            //devuelve la lista (vacía si hubo error)
            return lista;
        }

        ///guarda un nuevo registro en el api
        ///serializa la entidad y la envía como json al endpoint post

        public async Task<bool> Guardar(T entidad)
        {
            bool respuesta = false;

            try
            {
                //crea un cliente http para conectarse al api
                var cliente = new HttpClient();
                cliente.BaseAddress = new Uri(_baseurl);

                //convierte el objeto a json y lo prepara como contenido
                var contenido = new StringContent(JsonConvert.SerializeObject(entidad), Encoding.UTF8, "application/json");

                //envía la solicitud post al api con los datos
                var response = await cliente.PostAsync($"api/{typeof(T).Name}s", contenido);

                //si la respuesta fue correcta, cambia la bandera a true
                if (response.IsSuccessStatusCode)
                {
                    respuesta = true;
                }
            }
            catch
            {
                //si ocurre un error mantiene la respuesta en false
                respuesta = false;
            }

            return respuesta;
        }

        ///busca un registro específico por id o identificación
        ///envía un get al endpoint api/{entidad}/{id
        public async Task<T> Buscar(int? id)
        {
            T entidad = default(T);

            try
            {
                //crea el cliente http
                var cliente = new HttpClient();
                cliente.BaseAddress = new Uri(_baseurl);

                //envía la solicitud get con el id indicado
                var response = await cliente.GetAsync($"api/{typeof(T).Name}s/{id}");

                //si la respuesta fue correcta, convierte el json a objeto del tipo T
                if (response.IsSuccessStatusCode)
                {
                    var json_respuesta = await response.Content.ReadAsStringAsync();
                    var resultado = JsonConvert.DeserializeObject<T>(json_respuesta);
                    entidad = resultado;
                }
            }
            catch
            {
                //si ocurre un error retorna el valor por defecto
                entidad = default(T);
            }

            return entidad;
        }

        ///edita un registro existente en el api
        ///busca la propiedad Id o Identificacion de la entidad para saber cuál 
        public async Task<bool> Editar(T entidad)
        {
            bool respuesta = false;

            try
            {
                //crea el cliente http
                var cliente = new HttpClient();
                cliente.BaseAddress = new Uri(_baseurl);

                //usa reflexión para encontrar la propiedad Identificacion, Id o Cedula
                var prop =
                    entidad.GetType().GetProperty("IdMascota") ??        
                    entidad.GetType().GetProperty("Identificacion") ??    
                    entidad.GetType().GetProperty("Id") ??                
                    entidad.GetType().GetProperty("IdProcedimiento") ??   
                    entidad.GetType().GetProperty("Cedula") ??            
                    entidad.GetType().GetProperty("CedulaDueno");         

                if (prop == null)
                {
                    return false;
                }

                var id = prop.GetValue(entidad);

                //PUT api/{Entidad}/{idCorrecto}
                var contenido = new StringContent(JsonConvert.SerializeObject(entidad), Encoding.UTF8, "application/json");
                var response = await cliente.PutAsync($"api/{typeof(T).Name}s/{id}", contenido);

                if (response.IsSuccessStatusCode)
                {
                    respuesta = true;
                }

            }
            catch
            {
                //si ocurre un error mantiene la respuesta en false
                respuesta = false;
            }

            return respuesta;
        }

        ///elimina un registro en el api según su id
        ///envía una solicitud delete al endpoint 
        public async Task<bool> Eliminar(int? id)
        {
            bool respuesta = false;

            try
            {
                //crea el cliente http
                var cliente = new HttpClient();
                cliente.BaseAddress = new Uri(_baseurl);

                //envía la solicitud delete al api con el id
                var response = await cliente.DeleteAsync($"api/{typeof(T).Name}s/{id}");

                //si la respuesta fue correcta, devuelve true
                if (response.IsSuccessStatusCode)
                {
                    respuesta = true;
                }
            }
            catch
            {
                //si ocurre un error mantiene la respuesta en false
                respuesta = false;
            }

            return respuesta;
        }
    }
}
