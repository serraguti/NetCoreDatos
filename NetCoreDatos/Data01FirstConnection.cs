using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos
{
    public class Data01FirstConnection
    {
        //CREAMOS LOS OBJETOS NECESARIOS DE CONEXION
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        //EN EL CONSTRUCTOR INICIALIZAMOS LOS OBJETOS
        public Data01FirstConnection()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection();
            this.com = new SqlCommand();
        }
    }
}
