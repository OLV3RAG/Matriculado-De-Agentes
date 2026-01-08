using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;
using TablaTest.Entidades;

namespace TablaTest.DAO
{
    public class Datos
    {
        private string ConexString = "Server=.;Database=Tabla;USER ID=sa2;PASSWORD=42987;";

        public void CheckConex()
        {
            SqlConnection sqlConnection = new SqlConnection(ConexString);
            try
            {
                using (sqlConnection)
                {
                    sqlConnection.Open();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;

            }
        }

        public void ObtenerAgentes(Agente agentes)
        {
            SqlConnection sqlConnection = new SqlConnection(ConexString);
            List<Agente> listaAgentes = new List<Agente>();
            try
            {

                using (sqlConnection)
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.CommandText = "sp_ObtenerAgentes";
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Connection = sqlConnection;
                    using (var reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Agente agente = new Agente();
                            agente.Agentes = reader.GetInt32(0);
                            agente.Nombres = reader.GetString(1);
                            agente.Cedulas = reader.GetInt32(2);
                            agente.Estaatus = reader.GetBoolean(3);
                            agente.Tipo = reader.GetString(4);
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }


        }
        public Agente ConsultarInfoAgentes()
        {
            SqlConnection sqlConnection = new SqlConnection(ConexString);
            try
            {
                using (sqlConnection)
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.CommandText = "sp_ConsultarAgentes";
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Connection = sqlConnection;
                    using (var reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Agente agente = new Agente();
                            agente.Agentes = reader.GetInt32(0);
                            agente.Nombres = reader.GetString(1);
                            agente.Cedulas = reader.GetInt32(2);
                            agente.Estaatus = reader.GetBoolean(3);
                            agente.Tipo = reader.GetString(4);
                            return agente;
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return null;
        }
        public void sp_GuardarAgente(Agente agente)
        {
            SqlConnection sqlConnection = new SqlConnection("Server=.;Database=Tabla;USER ID=sa2;PASSWORD=42987;");
            try
            {
                using (sqlConnection)
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.CommandText = "sp_GuardarAgente";
                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlCommand.Connection = sqlConnection;
                    sqlCommand.Parameters.AddWithValue("@Agentes", agente.Agentes);
                    sqlCommand.Parameters.AddWithValue("@Nombres", agente.Nombres);
                    sqlCommand.Parameters.AddWithValue("@Cedulas", agente.Cedulas);
                    sqlCommand.Parameters.AddWithValue("@Estatus", agente.Estaatus);
                    sqlCommand.Parameters.AddWithValue("@Tipos", agente.Tipo);
                    int rowsAffected = sqlCommand.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("Agente insertado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("No se insertó ningún agente.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

        }
        public List<Agente> RefrescarTabla()
        {
            List<Agente> listaAgentes = new List<Agente>();
            SqlConnection sqlConnection = new SqlConnection(ConexString);
            try
            {
                using (sqlConnection)
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.CommandText = "sp_RefrescarTablaAgentes";
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Connection = sqlConnection;
                    using (var reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Agente agente = new Agente();
                            agente.Agentes = reader.GetInt32(0);
                            agente.Nombres = reader.GetString(1);
                            agente.Cedulas = reader.GetInt32(2);
                            agente.Estaatus = reader.GetBoolean(3);
                            agente.Tipo = reader.GetString(4);

                            listaAgentes.Add(agente);
                        }

                    }
                }

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return listaAgentes;
        }
        public Agente ActualizarAgente(Agente agente)
        {
            SqlConnection sqlConnection = new SqlConnection(ConexString);
            try
            {
                using (sqlConnection)
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.CommandText = "sp_ActualizarAgente";
                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlCommand.Connection = sqlConnection;
                    sqlCommand.Parameters.AddWithValue("@Agente", agente.Agentes);
                    sqlCommand.Parameters.AddWithValue("@Nombre", agente.Nombres);
                    sqlCommand.Parameters.AddWithValue("@Cedula", agente.Cedulas);
                    sqlCommand.Parameters.AddWithValue("@Estatus", agente.Estaatus);
                    sqlCommand.Parameters.AddWithValue("@Tipo", agente.Tipo);
                    int rowsAffected = sqlCommand.ExecuteNonQuery();
                    if (rowsAffected < 0)
                    {
                        Console.WriteLine("Agente actualizado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("No se actualizó ningún agente.");
                    }
                    return agente;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

        }
        public void EliminarAgente(Agente agente)
        {
            SqlConnection sqlConnection = new SqlConnection(ConexString);
            try
            {
                using (sqlConnection)
                {
                    sqlConnection.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_EliminarAgentes";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Connection = sqlConnection;
                    cmd.Parameters.AddWithValue("@Agentes", agente.Agentes);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public Agente ConsultarAgenteID(Agente agente)
        {
            List<Agente> listaAgentes = new List<Agente>();
            using (SqlConnection sqlConnection = new SqlConnection(ConexString))
            {
                sqlConnection.Open();
                SqlCommand cmd = new SqlCommand("sp_ObtenerAgentePorId");
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Connection = sqlConnection;

                cmd.Parameters.AddWithValue("@Agente", agente.Agentes);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
     
                        agente.Agentes = reader.GetInt32(0);   
                        agente.Nombres = reader.GetString(1);  
                        agente.Cedulas = reader.GetInt32(2);   
                        agente.Estaatus = reader.GetBoolean(3);
                        agente.Tipo = reader.GetString(4);
                        
                        listaAgentes.Add(agente);
                    }
                }
                return agente;
            }
        }
        public List<EstatusAgente> EstatusAgente()
        {
            List<EstatusAgente> listaEstatus = new List<EstatusAgente>();
            SqlConnection sqlConnection = new SqlConnection(ConexString);
            try
            {
                using (sqlConnection)
                {
                    sqlConnection.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "sp_EstatusAgente";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Connection = sqlConnection;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EstatusAgente status = new EstatusAgente();
                            status.ID = reader.GetInt32(0);
                            status.Descripcion = reader.GetString(1); 
                            listaEstatus.Add(status);
                        }
                        
                    }
                }
                
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return listaEstatus;
        }
        }
    }

 
        
    


