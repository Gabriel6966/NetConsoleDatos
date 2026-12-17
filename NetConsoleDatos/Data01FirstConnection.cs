using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace NetConsoleDatos
{
    public class Data01FirstConnection
    {
        //CREAMOS LOS OBJETOS NECESARIOS PARA LA CONEXION A LA BASE DE DATOS
        string connectionString;
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;

        //EN EL CONSTRUCTOR DE LA CLASE SE INICIALIZAN LOS OBJETOS
        public Data01FirstConnection()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.connection = new SqlConnection(this.connectionString);
            this.command = new SqlCommand();
            //Recuperamos el estado de la conexion mediante un evento
            this.connection.StateChange += Connection_StateChange;
        }

        private void Connection_StateChange(object sender, System.Data.StateChangeEventArgs e)
        {
            Console.WriteLine($"Estado de la conexion: {e.OriginalState} -> {e.CurrentState}");
        }


        public void Conectar()
        {
            if(this.connection.State == System.Data.ConnectionState.Open)
            {
                Debug.WriteLine("La conexion ya estaba abierta");
            }
            else
            {
                this.connection.Open();
                Debug.WriteLine("Conexion abierta");
            }
        }


        public void Desconectar()
        {
            this.connection.Close();
            Debug.WriteLine("Conexion cerrada");
        }

        public void LeerDatos()
        { 
            string sql = "SELECT * FROM EMP";
            this.command.Connection = this.connection;
            this.command.CommandType = System.Data.CommandType.Text;
            this.command.CommandText = sql;
            this.reader = this.command.ExecuteReader();
            //Recorremos el objeto reader para mostrar los datos de la tabla EMP
            while (this.reader.Read())
            {
                Console.WriteLine($"EmpNo: {this.reader["EMP_NO"]}, Apellido: {this.reader["APELLIDO"]}, Oficio: {this.reader["OFICIO"]}");
            }
            //Cerramos el objeto reader
            this.reader.Close();

            //Las columnas se leen con for
            //y las filas con while
        }

    }
}
