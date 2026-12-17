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
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
            //RECUPERAMOS EL ESTADO DE LA CONEXION MEDIANTE UN EVENTO
            this.cn.StateChange += Cn_StateChange;
        }

        private void Cn_StateChange(object sender, System.Data.StateChangeEventArgs e)
        {
            Console.WriteLine($"Estado de la conexión: {e.OriginalState} -> {e.CurrentState}");
        }

        public void Conectar()
        {
            if (this.cn.State == System.Data.ConnectionState.Open)
            {
                Console.WriteLine("Ya estabamos conectados");
            }else
            {
                this.cn.Open();
                Console.WriteLine("Conectado bbdd correctamente");
            }
        }

        public void Desconectar()
        {
            this.cn.Close();
            Console.WriteLine("Desconectado correctamente");
        }

        public void LeerDatos()
        {
            string sql = "SELECT * FROM EMP";
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            this.reader = this.com.ExecuteReader();
            //columnas es con for
            for (int i = 0; i < this.reader.FieldCount; i++)
            {
                string columna = this.reader.GetName(i);
                Console.WriteLine(columna);
            }
            while (this.reader.Read())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                Console.WriteLine(apellido);
            }
            this.reader.Close();
        }
    }
}
