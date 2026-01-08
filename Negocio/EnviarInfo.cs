using System;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Xml.Linq;
using TablaTest.DAO;
using TablaTest.Entidades;

namespace TablaTest.Negocio
{
    public class EnviarInfo
    {
        public void EnviarInf()
        {
            Datos datos = new Datos();
            datos.CheckConex();
        }

        public void GuardarInfoAgente(Agente agente)
        {
            Datos datos = new Datos();
            datos.sp_GuardarAgente(agente);

        }
      public void MostrarInfoAgente(Agente agente)
        {
            Datos datos = new Datos();
           agente = datos.ConsultarInfoAgentes();
        }
        public List<Agente> RefrescarTablaAgentes()
        {
            List<Agente> agentes = new List<Agente>();
            Datos datos = new Datos();
            agentes = datos.RefrescarTabla();
            return agentes;
        }

        public void ActualizarInfoAgente(Agente agente)
       {
            Datos datos = new Datos();
            datos.ActualizarAgente(agente);
        }

        public void EliminarInfoAgente(Agente agente)
        {
            Datos datos = new Datos();
            datos.EliminarAgente(agente);
        }
        public Agente ConsultarInfoAgente(Agente agente)
        {
            Datos datos = new Datos();
            datos.ConsultarAgenteID(agente);
            return agente;
        }
        public List<EstatusAgente> EstatusAgente()
        {
            List<EstatusAgente> listaEstatus = new List<EstatusAgente>();
            Datos datos = new Datos();
            EstatusAgente estatus = new EstatusAgente();
            listaEstatus = datos.EstatusAgente();
            return listaEstatus;
        }
    }
}

