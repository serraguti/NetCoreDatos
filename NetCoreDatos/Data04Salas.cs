using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos
{
    public class Data04Salas
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public Data04Salas()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task GetSalasAsync()
        {
            string sql = "select DISTINCT nombre from SALA";
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                Console.WriteLine(this.reader["nombre"].ToString());
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
        }

        public async Task UpdateNombreSalaAsync(string oldname, string newname)
        {
            string sql = "update SALA set nombre=@newname where nombre=@oldname";
            this.com.Parameters.AddWithValue("@newname", newname);
            this.com.Parameters.AddWithValue("@oldname", oldname);
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            int afectados = await this.com.ExecuteNonQueryAsync();
            Console.WriteLine($"Filas afectadas: {afectados}");
            this.com.Parameters.Clear();
            await this.cn.CloseAsync();
        }
    }
}
