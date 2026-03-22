using MySqlConnector;
using System;
using System.Collections.Generic;

namespace practicaBD
{
    internal class Datos
    {
        string cadenaConexion = "Server=localhost;Database=practica9;Uid=ricardo;Pwd=TrueBasix3;";

        private MySqlConnection Conexion()
        {
            try
            {
                MySqlConnection conexion = new MySqlConnection(cadenaConexion);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;
            }
        }

        public bool Ejecutar(string consulta)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand(consulta, Conexion());
                cmd.ExecuteNonQuery();
                return true;
            }
            catch { return false; }
        }

        public bool ExisteContrasena(string contrasena)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM contrasenas WHERE contrasena='{contrasena}' AND activa=1;";
                MySqlCommand cmd = new MySqlCommand(query, Conexion());
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            catch { return false; }
        }

        public (string desc, string pass, bool activa)? ObtenerPorId(int id)
        {
            try
            {
                string query = $"SELECT descripcion, contrasena, activa FROM contrasenas WHERE id={id};";
                MySqlCommand cmd = new MySqlCommand(query, Conexion());
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return (reader.GetString(0), reader.GetString(1), reader.GetInt32(2) == 1);
                return null;
            }
            catch { return null; }
        }

        public List<(int id, string desc, string pass)> ObtenerTodas()
        {
            var lista = new List<(int, string, string)>();
            try
            {
                string query = "SELECT id, descripcion, contrasena FROM contrasenas WHERE activa=1;";
                MySqlCommand cmd = new MySqlCommand(query, Conexion());
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                    lista.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
            }
            catch { }
            return lista;
        }
        public bool ExisteDescripcion(string descripcion)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM contrasenas WHERE descripcion='{descripcion}' AND activa=1;";
                MySqlCommand cmd = new MySqlCommand(query, Conexion());
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            catch { return false; }
        }
    }

    
    }