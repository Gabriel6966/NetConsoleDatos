using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetConsoleDatos
{
    public class Data02Parametros
    {
        //Conexiones a la base de datos
        string connectionString;
        SqlConnection connection;
        SqlCommand command;
        SqlDataReader reader;

        public Data02Parametros()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.connection = new SqlConnection(this.connectionString);
            this.command = new SqlCommand();
        }


        public void Conectar()
        {
            this.connection.Open();
        }

        public void Desconectar()
        {
            this.connection.Close();
        }

        //Mediante un metodo buscamos empleados de un departamento que pedimos por teclado
        /*public void BuscarEmpleados()
        {
            //Buscador para mostrar los empleados de un departamento que pidamos por teclado
            Console.WriteLine("Introduce el numero de departamento");
            int deptNo = Convert.ToInt32(Console.ReadLine());
            //Creamos la consulta parametrizada
            string sql = "SELECT * FROM EMP WHERE DEPT_NO = @DEPTNO";
            //Creamos el objeto command
            this.command.Connection = this.connection;
            this.command.CommandType = System.Data.CommandType.Text;
            //Creamos el parametro y lo añadimos al objeto command
            //Con esto evitamos la inyeccion SQL y hacemos que la consulta sea mas segura
            SqlParameter paramDeptNo = new SqlParameter();
            paramDeptNo.ParameterName = "@DEPTNO";

            paramDeptNo.SqlDbType = System.Data.SqlDbType.Int;
            paramDeptNo.Value = deptNo;
            this.command.Parameters.Add(paramDeptNo);
            //Asignamos la consulta al objeto command
            this.command.CommandText = sql;
            //Ejecutamos la consulta y obtenemos el objeto reader

            //En caso de que se ejecute la consulta varias veces, debemos cerrar el objeto reader antes de volver a ejecutar la consulta

            this.reader = this.command.ExecuteReader();


            //Recorremos el objeto reader para mostrar los datos de la tabla por el departamento que hemos pedido por teclado
            while (this.reader.Read())
            {
                Console.WriteLine($"Empleado: {this.reader["APELLIDO"]}, Salario: {this.reader["SALARIO"]}");
            }

            //Limpiamos los parametros del objeto command
            this.command.Parameters.Clear();

            //Cerramos el objeto reader
            this.reader.Close();
  
            //Cerramos la conexion
            this.connection.Close();
        }
        */


        //Metodo con async
        public async Task BuscarEmpleadoAsync(int dato) {

            string sql = "SELECT * FROM EMP WHERE DEPT_NO = @DEPTNO";
            this.command.Parameters.AddWithValue("@DEPTNO", dato);
            this.command.Connection = this.connection;
            this.command.CommandType = System.Data.CommandType.Text;
            this.command.CommandText = sql;

            await this.connection.OpenAsync();
            this.reader = await this.command.ExecuteReaderAsync();
            //Recorremos el objeto reader para mostrar los datos de la tabla por el departamento que hemos pedido por teclado
            while (await this.reader.ReadAsync())
            {
                Console.WriteLine($"Empleado: {this.reader["APELLIDO"]}, Salario: {this.reader["SALARIO"]}");
            }
            //Cerramos parametros, reader y conexion
            this.command.Parameters.Clear();
            await this.reader.CloseAsync();
            await this.connection.CloseAsync();

        }


    }
    }
