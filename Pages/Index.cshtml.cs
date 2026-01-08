using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;
using System.Net.NetworkInformation;
using TablaTest.DAO;
using TablaTest.Entidades;
using TablaTest.Negocio;
using X.PagedList;
using X.PagedList.Extensions;

namespace TablaTest.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        public List<Agente> AgentesList { get; set; }
        public IPagedList<Agente> PagedAgentesList { get; set; }
        
        [TempData]
        public bool showModal { get; set; }
        [BindProperty]
        public int EstatusSeleccionado { get; set; }
        [BindProperty]
        public Agente AgenteEdicion { get; set; }

        public List<SelectListItem> EstatusAgentes { get; set; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }
        public void OnGet(int? pagina)
        {
            EnviarInfo enviarInfo = new EnviarInfo();
            AgentesList = enviarInfo.RefrescarTablaAgentes();

            var numPagina = pagina ?? 1;
            var tamanioPag = 5;
            PagedAgentesList = AgentesList.ToPagedList(numPagina, tamanioPag);
        }
        public IActionResult OnPostProcessButton(string nombre, int? pagina)
        {
            EnviarInfo enviarInfo = new EnviarInfo();
            Agente agente = new Agente();
            Datos datos = new Datos();
            datos.CheckConex();
            datos.ObtenerAgentes(agente);
            CargarCombo();
            CargarTabla();
            return Page();
        }

        public IActionResult OnPostGuardar(int Agentes, string Nombres, int Cedulas, string Tipos, int? pagina)
        {
            EnviarInfo enviarInfo = new EnviarInfo();
            Agente agente1 = new Agente();
            agente1.Agentes = Agentes;
            agente1.Nombres = Nombres;
            agente1.Cedulas = Cedulas;
            agente1.Tipo = Tipos;
            if (EstatusSeleccionado == 1)
            {
                agente1.Estaatus = true;
            }
            else
            {
                agente1.Estaatus = false;
            }
            enviarInfo.GuardarInfoAgente(agente1);
            CargarCombo();
            CargarTabla();
            return Page(); // recarga la página
        }

        public IActionResult OnPostEditar(int ClaveAgente, int? pagina)
        {
            EnviarInfo enviarInfo = new EnviarInfo();
            AgentesList = enviarInfo.RefrescarTablaAgentes();
            CargarCombo();
            CargarTabla();
            return Page();        
        }
        public async  Task<IActionResult> OnPostUpdate(int Agentes, string Nombres, int Cedulas, int Estatus, string Tipos, int? pagina)
        {
            Agente agenteEdited = new Agente();
            agenteEdited = AgenteEdicion;
            Agente agente1 = new Agente();
            agente1.Agentes = Agentes;
            agente1.Nombres = Nombres;
            agente1.Cedulas = Cedulas;
            agente1.Tipo = Tipos;            
            if (Estatus == 1)
            {
                agente1.Estaatus = true;
                AgenteEdicion = agente1;
            }
            else
            {
                agente1.Estaatus = false;
                AgenteEdicion = agente1;

            } 
           
            EstatusAgente estatus = new EstatusAgente();
            EnviarInfo enviarInfo = new EnviarInfo();
            enviarInfo.ActualizarInfoAgente(agente1);
            CargarCombo();
            CargarTabla();
            return Page();
        }
        public IActionResult OnPostEliminar(int agenteId, string agenteName, int? pagina)
        {
            Agente agente = new Agente
            {
                Agentes = agenteId,
                Nombres = agenteName
            };
            EnviarInfo enviarInfo = new EnviarInfo();
            enviarInfo.EliminarInfoAgente(agente);
            AgentesList = enviarInfo.RefrescarTablaAgentes();
            CargarCombo();
            CargarTabla();
            return Page();
        }

        public IActionResult OnPostConsultar(int agenteId)
        {
            Agente agente = new Agente { Agentes = agenteId };
            try
            {
                EnviarInfo cmd = new EnviarInfo();
                cmd.ConsultarInfoAgente(agente);

                if (!string.IsNullOrEmpty(agente.Nombres))
                {
                    AgenteEdicion = agente;
                    showModal = true;
                   
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "No se encontro el agente");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error: " + ex.Message);
            }
            CargarCombo();
            CargarTabla();
            return Page();
        }
        public IActionResult OnPostNewAgente()
        {
            int estatus = EstatusSeleccionado;

            CargarCombo();
            CargarTabla();
            showModal = true;
            Console.WriteLine("Estatus seleccionado: " + estatus);
            return Page();
        }
        public void OnPostConsultarAgente(int agenteId)
        {
            Agente agente = new Agente
            {
                Agentes = agenteId
            };
            EnviarInfo enviarInfo = new EnviarInfo();
            enviarInfo.ConsultarInfoAgente(agente);
            AgentesList = enviarInfo.RefrescarTablaAgentes();
            CargarCombo();
            CargarTabla();
        }
        
        public void CargarTabla(int? pagina = 1)
        {
            EnviarInfo enviarInfo = new EnviarInfo();
            AgentesList = enviarInfo.RefrescarTablaAgentes();

            var numPagina = pagina;
            var tamanioPag = 5;
            PagedAgentesList = AgentesList.ToPagedList(1, 5);
        }
        public void CargarCombo()
        {
            EnviarInfo enviarInfo = new EnviarInfo();
            List<EstatusAgente> estatusAgentes = new List<EstatusAgente>();
            estatusAgentes = enviarInfo.EstatusAgente();
            List<SelectListItem> items = new List<SelectListItem>();

            SelectListItem select = new SelectListItem();

            foreach (var estatus in estatusAgentes)
            {
                select = new SelectListItem
                {
                    Value = estatus.ID.ToString(),
                    Text = estatus.Descripcion
                };
                items.Add(select);
            }
            EstatusAgentes = items;
        }

    }
}

    


