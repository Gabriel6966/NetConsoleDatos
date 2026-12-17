using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetConsoleDatos
{
    public class Data03DeleteEnfermo
    {
        string connectionString;
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;

        //Metodo para inicializar los objetos de la clase
        public Data03DeleteEnfermo()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.connection = new SqlConnection(this.connectionString);
            this.command = new SqlCommand();
        }

        //Metodo para eliminar un enfermo de la base de datos
        public async Task DeleteEnfermoAsync(int inscripcion)
        {

            await this.connection.OpenAsync();
            //Creamos la consulta parametrizada
            string sql = "DELETE FROM ENFERMO WHERE INSCRIPCION = @INSCRIPCION";
            //Creamos el objeto command
            this.command.Connection = this.connection;
            this.command.CommandType = System.Data.CommandType.Text;
            //Creamos el parametro y lo añadimos al objeto command
            SqlParameter paramInscripcion = new SqlParameter();
            paramInscripcion.ParameterName = "@INSCRIPCION";
            paramInscripcion.SqlDbType = System.Data.SqlDbType.Int;
            paramInscripcion.Value = inscripcion;
            this.command.Parameters.Add(paramInscripcion);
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

        //Metodo para leer los enfermos de la base de datos
        public async Task LeerEnfermosAsync()
        {
            await this.connection.OpenAsync();
            //Creamos la consulta parametrizada
            string sql = "SELECT * FROM ENFERMO";
            //Creamos el objeto command
            this.command.Connection = this.connection;
            this.command.CommandType = System.Data.CommandType.Text;
            //Asignamos la consulta al objeto command
            this.command.CommandText = sql;
            //Ejecutamos la consulta y obtenemos el objeto reader
            this.reader = await this.command.ExecuteReaderAsync();
            //Mostramos los datos de los enfermos
            while (await this.reader.ReadAsync())
            {
                Console.WriteLine($"Inscripcion: {this.reader["INSCRIPCION"]}, Nombre: {this.reader["APELLIDO"]}, Direccion: {this.reader["DIRECCION"]}, Fecha de nacimiento: {this.reader["FECHA_NAC"]}, Sexo: {this.reader["S"]}, Numero de seguro: {this.reader["NSS"]}");
            }
            //Cerramos el objeto reader
            await this.reader.CloseAsync();
            //Cerramos la conexion
            await this.connection.CloseAsync();

        }

    }
}
