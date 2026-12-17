using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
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
        }

        public void Conectar()
        {
            if(this.connection.State == System.Data.ConnectionState.Open)
            {
                Console.WriteLine("La conexion ya estaba abierta");
            }
            else
            {
                this.connection.Open();
            }
        }

        public void Desconectar()
        {
            this.connection.Close();
            Console.WriteLine("Conexion cerrada");
        }
    }
}
