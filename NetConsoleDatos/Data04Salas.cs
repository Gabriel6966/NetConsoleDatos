using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetConsoleDatos
{
    public class Data04Salas
    {

        //Conexiones
        string connectionString;
        SqlConnection connection;
        SqlCommand command;

        public Data04Salas()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.connection = new SqlConnection(this.connectionString);
            this.command = new SqlCommand();
        }


        //Metodo para mostrar los nombres de sala
        public async Task LeerSalasAsync()
        {
            await this.connection.OpenAsync();
            //Creamos la consulta parametrizada
            string sql = "SELECT NOMBRE FROM SALA";
            //Creamos el objeto command
            this.command.Connection = this.connection;
            this.command.CommandType = System.Data.CommandType.Text;
            //Asignamos la consulta al objeto command
            this.command.CommandText = sql;
            //Ejecutamos la consulta y obtenemos el objeto reader
            SqlDataReader reader = await this.command.ExecuteReaderAsync();
            //Mostramos los nombres de sala
            while (await reader.ReadAsync())
            {
                Console.WriteLine(reader["NOMBRE"].ToString());
            }
            //Cerramos el objeto reader
            await reader.CloseAsync();
            //Cerramos la conexion
            await this.connection.CloseAsync();
        }


        //Metodo para cambiar el nombre de una sala pidiendo el nombre antiguo e introduciendo el nuevo nombre
        public async Task CambiarNombreSalaAsync(string nombreAntiguo, string nombreNuevo)
        {
            await this.connection.OpenAsync();
            //Creamos la consulta parametrizada
            string sql = "UPDATE SALA SET NOMBRE = @NOMBRE_NUEVO WHERE NOMBRE = @NOMBRE_ANTIGUO";
            //Creamos el objeto command
            this.command.Connection = this.connection;
            this.command.CommandType = System.Data.CommandType.Text;
            //Creamos los parametros y los añadimos al objeto command
            SqlParameter paramNombreAntiguo = new SqlParameter();
            paramNombreAntiguo.ParameterName = "@NOMBRE_ANTIGUO";
            paramNombreAntiguo.SqlDbType = System.Data.SqlDbType.VarChar;
            paramNombreAntiguo.Value = nombreAntiguo;
            this.command.Parameters.Add(paramNombreAntiguo);
            SqlParameter paramNombreNuevo = new SqlParameter();
            paramNombreNuevo.ParameterName = "@NOMBRE_NUEVO";
            paramNombreNuevo.SqlDbType = System.Data.SqlDbType.VarChar;
            paramNombreNuevo.Value = nombreNuevo;
            this.command.Parameters.Add(paramNombreNuevo);
            //Asignamos la consulta al objeto command
            this.command.CommandText = sql;
            //Ejecutamos la consulta y obtenemos el numero de filas afectadas
            int filasAfectadas = await this.command.ExecuteNonQueryAsync();
            Console.WriteLine($"Filas afectadas: {filasAfectadas}");
            //Limpiamos los parametros del objeto command
            this.command.Parameters.Clear();
            //Cerramos la conexion
            await this.connection.CloseAsync();
        }

    }
}
