using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiEstudiantes.Infraestructura.Conexion
{
    public class Conexion
    {

        private IConfiguration configroot;

        public Conexion(IConfiguration _configroot)
        {
            configroot = _configroot;
        }


        public string ObtenerDatosConexion()
        {

            MySqlConnectionStringBuilder connectionStringBuilder = new MySqlConnectionStringBuilder
            {
                Server = configroot[$"Servidor"],
                Database = configroot[$"BaseDeDatos"],
                UserID = configroot[$"User"],
                Password = configroot[$"Pass"]
            };

            return connectionStringBuilder.ConnectionString;
        }

    }
}
