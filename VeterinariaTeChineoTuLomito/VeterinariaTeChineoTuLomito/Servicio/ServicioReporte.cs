using VeterinariaTeChineoTuLomito.Models;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json;



namespace VeterinariaTeChineoTuLomito.Servicios
{

    /// servicio para reportes que hereda toda la lógica del ServicioBase

        public class ServicioReporte : ServicioBase<Reporte>
    {
        //obtiene las vacunas programadas para la próxima semana
        public async Task<List<Reporte>> GetVacunasProximas()
        {
            var lista = new List<Reporte>(); //acumula resultados

            try
            {
                //crea cliente http
                var cliente = new HttpClient();
                cliente.BaseAddress = new Uri(_baseurl); //usa la base del servicio

                //envia la solicitud get al endpoint de reportes
                var response = await cliente.GetAsync("api/Reportes/VacunasProximas");

                //si ok deserializa json a lista
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    lista = JsonConvert.DeserializeObject<List<Reporte>>(json);
                }
            }
            catch
            {
                //si falla devuelve lista vacia
                lista = new List<Reporte>();
            }

            //retorna lista (vacia si no hay datos)
            return lista;
        }

    }
}
