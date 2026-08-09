using DSW1_T2_SejuroAlfaro_ConsumoServicios.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;

namespace DSW1_T2_SejuroAlfaro_ConsumoServicios.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string apiBase = "https://localhost:7228";

        public EmpleadosController(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(apiBase);
        }

        async Task<List<Empleado>> listEmpleados()
        {
            var response = await _httpClient.GetAsync("api/Empleado/GetEmpleados");
            var content = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Empleado>>(content) ?? new List<Empleado>();
            return await Task.Run(() => lista);
        }

        async Task<List<Departamento>> listDepartamentos()
        {
            var response = await _httpClient.GetAsync("api/Empleado/GetDepartamentos");
            var content = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Departamento>>(content) ?? new List<Departamento>();
            return await Task.Run(() => lista);
        }

        async Task<string> actualizarEmpleado(Empleado empleado)
        {
            var json = JsonConvert.SerializeObject(empleado);
            var body = new StringContent(json, Encoding.UTF8, "application/json");
            var request = await _httpClient.PutAsync("api/Empleado/ActualizarEmpleado", body);
            var response = await request.Content.ReadAsStringAsync();
            var apiResponse = JsonConvert.DeserializeObject<ApiResponse<object>>(response) ?? new ApiResponse<object>();
            var mensaje = apiResponse.message;
            return await Task.Run(() => mensaje);
        }

        const int TAMANIO_PAGINA = 5;

        [HttpGet]
        public async Task<IActionResult> ListadoEmpleados(int? pagina)
        {
            var lista = await listEmpleados();
            int paginaActual = pagina ?? 1;
            int totalRegistros = lista.Count;
            int totalPaginas = Math.Max(1, (int)Math.Ceiling((double)totalRegistros / TAMANIO_PAGINA));
            paginaActual = Math.Clamp(paginaActual, 1, totalPaginas);

            var registros = lista
                .Skip((paginaActual - 1) * TAMANIO_PAGINA)
                .Take(TAMANIO_PAGINA)
                .ToList();

            ViewData["paginaActual"] = paginaActual;
            ViewData["totalPaginas"] = totalPaginas;

            return View(registros);
        }

        [HttpGet]
        public async Task<IActionResult> ActualizarEmpleado(int cod_empleado)
        {
            var empleados = await listEmpleados();
            var empleado = empleados.FirstOrDefault(e => e.CodigoEmpleado == cod_empleado);

            if (empleado == null)
            {
                TempData["message"] = "El empleado a actualizar no existe!";
                return RedirectToAction("ListadoEmpleados");
            }

            var departamentos = await listDepartamentos();
            ViewBag.departamentos = new SelectList(departamentos, "CodigoDepartamento", "NombreDepartamento", empleado.CodigoDepartamento);

            return View(empleado);
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarEmpleado(Empleado empleado)
        {
            var mensaje = await actualizarEmpleado(empleado);
            TempData["message"] = mensaje;
            return RedirectToAction("ListadoEmpleados");
        }
    }
}