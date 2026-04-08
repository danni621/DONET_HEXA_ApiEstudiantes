using ApiEstudiantes.Comun.Entidades;
using ApiEstudiantes.Comun.Interfaces.Infraestrucutra;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Infraestructura.Datos.Materia_Profesor
{
    public class DatosMateriaProfesor: IDatosMateriaProfesor
    {
        private readonly string _conexion;
        public string ConsulMateriaProfesor;

        private static MySqlConnection _connection { get; set; }

        public DatosMateriaProfesor(string conexion)
        {
            ConsulMateriaProfesor = @"paConsultarMateriaProfesorAll";

            _conexion = conexion;
        }

        public List<MateriaProfesor> ConsultarMateriaProfesor()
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

                    MySqlCommand cmd = new(ConsulMateriaProfesor, _connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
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
