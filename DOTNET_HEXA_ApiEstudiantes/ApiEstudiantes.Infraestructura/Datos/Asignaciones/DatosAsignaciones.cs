using ApiEstudiantes.Comun.Entidades;
using MySql.Data.MySqlClient;
using System.Data;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;


namespace ApiEstudiantes.Infraestructura.Datos.Asignaciones
{
    public class DatosAsignaciones: IDatosAsignaciones
    {
        public string InsertAsignaciones;
        public string UpdateAsignaciones;
        public string ConsulMateriaEstudiante;
        private readonly string _conexion;
        private static MySqlConnection _connection { get; set; }

        public DatosAsignaciones(string conexion)
        {

            InsertAsignaciones = @"paInsertAsignaciones";

            UpdateAsignaciones = @"paUpdateAsignaciones";

            ConsulMateriaEstudiante = @"paConsultarMateriaProfesor";
            
            _conexion = conexion;   
        }

        public void GuardarMaterias(string id, int idmatpro)
        {
            using MySqlConnection conn = new MySqlConnection(_conexion);
            try
            {
                conn.Open();
                MySqlCommand cmd = new(InsertAsignaciones, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("Id", id);
                cmd.Parameters.AddWithValue("IdMateriaProfe", idmatpro);
                cmd.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                conn.Close();
            }
        }
        public void UpdateMaterias(string id)
        {
            using MySqlConnection conn = new MySqlConnection(_conexion);
            try
            {
                conn.Open();
                MySqlCommand cmd = new(UpdateAsignaciones, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("Id", id);
                cmd.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                conn.Close();
            }
        }

        public List<MateriaProfesor> ConsultarMateriaEstudiante(string id)
        {
            List<MateriaProfesor> datos = new List<MateriaProfesor>();
            try
            {
                using (_connection = new MySqlConnection(_conexion))
                {
                    if (_connection.State == ConnectionState.Closed)
                    {
                        _connection.Open();
                    }

                    MySqlCommand cmd = new(ConsulMateriaEstudiante, _connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("Id", id);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            MateriaProfesor resp = new MateriaProfesor()
                            {
                                id_materia_profesor = Convert.ToInt32(reader["id_materia_profesor"].ToString()),
                                nombre = reader["nombre"].ToString()
                            };
                            datos.Add(resp);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                _connection.Close();
            }
            return datos;
        }

    }
}
