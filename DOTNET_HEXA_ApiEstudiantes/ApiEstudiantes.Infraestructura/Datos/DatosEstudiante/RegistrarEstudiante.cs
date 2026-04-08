using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using ApiEstudiantes.Comun.Entidades;
using MySql.Data.MySqlClient;
using System.Data;


namespace ApiEstudiantes.Infraestructura.Datos.DatosEstudiante
{
    public class RegistrarEstudiante : IRegistrarEstudiante
    {
        private readonly string _conexion;
        public string InsertarEstudiante;
        public string ConsulEstudiante;
        public string ConsulCorreo;
        public string RegistrosEstudiante; 

        private static MySqlConnection _connection { get; set; }

        public RegistrarEstudiante(string conexion)
        {

            InsertarEstudiante = @"paInsertEstudiante";
            ConsulEstudiante = @"paConsultaEstudiante";
            ConsulCorreo = @"paConsultarCorreo";
            RegistrosEstudiante = @"paRegistrosEstudiantes";


            _conexion = conexion;
        }


        public int RegisEstudiante(Estudiante estudiante)
        {
            int idestudiante = 0;
            using MySqlConnection conn = new MySqlConnection(_conexion);
            try
            {
                conn.Open();
                MySqlCommand cmd = new(InsertarEstudiante, conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("Nombre", estudiante.nombre);
                cmd.Parameters.AddWithValue("Email", estudiante.email);
                cmd.Parameters.AddWithValue("Pass", estudiante.password);
                idestudiante = Convert.ToInt32(cmd.ExecuteScalar());

            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                conn.Close();
            }
            return idestudiante;
        }

        public bool ConsultarEmail(Estudiante estudiante)
        {
            bool resp = false;
            try
            {
                using (_connection = new MySqlConnection(_conexion))
                {
                    if (_connection.State == ConnectionState.Closed)
                    {
                        _connection.Open();
                    }

                    MySqlCommand cmd = new(ConsulCorreo, _connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("Email", estudiante.email);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        resp = true;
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
            return resp;
        }

        public int ConsultarEstudiante(Estudiante estudiante)
        {
            int idestudiante = 0;
            try
            {
                using (_connection = new MySqlConnection(_conexion))
                {
                    if (_connection.State == ConnectionState.Closed)
                    {
                        _connection.Open();
                    }

                    MySqlCommand cmd = new(ConsulEstudiante, _connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    cmd.Parameters.AddWithValue("Email", estudiante.email);
                    cmd.Parameters.AddWithValue("Pass", estudiante.password);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            idestudiante = Convert.ToInt32(reader["id_estudiante"].ToString());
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
            return idestudiante;
        }

        public List<Estudiante> ConsultarRegisEstudiante()
        {
            List<Estudiante> datos = new List<Estudiante>();
            try
            {
                using (_connection = new MySqlConnection(_conexion))
                {
                    if (_connection.State == ConnectionState.Closed)
                    {
                        _connection.Open();
                    }

                    MySqlCommand cmd = new(RegistrosEstudiante, _connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Estudiante resp = new Estudiante()
                            {
                                nombre = reader["nombre"].ToString(),
                                email = reader["correo_electronico"].ToString(),
                                password = ""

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
