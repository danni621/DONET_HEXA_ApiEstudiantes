using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Infraestructura.Datos.Materia_Estudiante
{
    public class DatosMateriasEstudiante : IDatosMateriasEstudiante
    {
        private readonly string _conexion;
        public string ConsulMateriaEstudiante;

        private static MySqlConnection _connection { get; set; }

        public DatosMateriasEstudiante(string conexion)
        {
            ConsulMateriaEstudiante = @"paConsultarMateriaEstudiante";

            _conexion = conexion;
        }

        public List<string> ConsultarMateriasEstudiante(string id)
        {
            List<string> datos = new List<string>();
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
                            string resp = reader["nombre"].ToString();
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
