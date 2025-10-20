using _4JLSC_JhonatanGuizar_10cs;
using Formulario.Core;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formulario.Infrastructure
{
    public class RegistrosBD
    {
        private readonly string conexionString;

        public RegistrosBD(string connectionString)
        {
            conexionString = connectionString;
        }

        /* 
        public void InsertarRegistro(string nombre, string apellidos, int edad, decimal estatura, string telefono, string genero)
        {
            const string sql = @"
            INSERT INTO registros (Nombre, Apellidos, Edad, Estatura, Telefono, Genero)
            VALUES (@Nombre, @Apellidos, @Edad, @Estatura, @Telefono, @Genero);";

            using (var connection = new MySqlConnection(conexionString))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellidos", apellidos);
                cmd.Parameters.AddWithValue("@Edad", edad);
                cmd.Parameters.AddWithValue("@Estatura", estatura);
                cmd.Parameters.AddWithValue("@Telefono", telefono);
                cmd.Parameters.AddWithValue("@Genero", genero);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
        */

        public List<Registro> GetRegistros()
        {
            const string sql = @"
            SELECT Id, Nombre, Apellidos, Edad, Estatura, Telefono, Genero
            FROM registros
            ORDER BY Id DESC;";

            var lista = new List<Registro>();

            using (var connection = new MySqlConnection(conexionString))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Registro
                        {
                            Id = reader.GetInt32("Id"),
                            Nombre = reader.GetString("Nombre"),
                            Apellidos = reader.GetString("Apellidos"),
                            Estatura = reader.GetFloat("Estatura"),
                            Edad = reader.GetInt32("Edad"),
                            Telefono = reader.GetInt64("Telefono"),
                            Genero = reader.GetString("Genero")
                        });
                    }
                }
            }
            return lista;
        }

        // Buscar por nombre, apellidos o teléfono
        public List<Registro> BuscarUsuarios(string filtro)
        {
            string sql = @"
            SELECT Id, Nombre, Apellidos, Telefono, Estatura, Edad, Genero
            FROM registros
            WHERE Nombre LIKE @Filtro OR Apellidos LIKE @Filtro OR Telefono LIKE @Filtro
            ORDER BY Id DESC;";

            var lista = new List<Registro>();

            using (var connection = new MySqlConnection(conexionString))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Filtro", $"%{filtro}%");
                connection.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Registro
                        {
                            Id = reader.GetInt32("Id"),
                            Nombre = reader.GetString("Nombre"),
                            Apellidos = reader.GetString("Apellidos"),
                            Telefono = reader.GetInt64("Telefono"),
                            Estatura = reader.GetFloat("Estatura"),
                            Edad = reader.GetInt32("Edad"),
                            Genero = reader.GetString("Genero")
                        });
                    }
                }
            }
            return lista;
        }
    }
}
