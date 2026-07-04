using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Punto
{
    internal class Conexion
    {
        private static string cadena =
     "Server=localhost;Database=puntodb;Uid=root;Pwd=;Port=3306;";

        public static MySqlConnection Instancia()
        {
            return new MySqlConnection(cadena);
        }
    }
}