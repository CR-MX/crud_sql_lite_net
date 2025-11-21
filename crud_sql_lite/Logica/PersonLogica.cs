using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using crud_sql_lite.Modelo;
using System.Data.SQLite;

namespace crud_sql_lite.Logica
{
    public  class PersonLogica
    {
        private static string cadena = "Data Source=testDB.db;Version=3;";

        private static PersonLogica _instancia = null;

        public PersonLogica()
        {

        }

        public static PersonLogica Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    _instancia = new PersonLogica();
                }
                return _instancia;
            }
        }

        public bool Save(Person obj)
        {
            bool respuesta = true;
            SQLiteConnection cn = new SQLiteConnection(cadena);
            try
            {
                cn.Open();
                string sql = "INSERT INTO person (name, last_name, phone) VALUES (@Name, @LastName, @Phone)";
                SQLiteCommand cmd = new SQLiteCommand(sql, cn);
                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@LastName", obj.LastName);
                cmd.Parameters.AddWithValue("@Phone", obj.Phone);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                respuesta = false;
            }
            finally
            {
                cn.Close();
            }
            return respuesta;
        }

        public List<Person> Listar()
        {
            List<Person> oLista = new List<Person>();

            SQLiteConnection cn = new SQLiteConnection(cadena);
            try
            {
                cn.Open();
                string sql = "SELECT id, name, last_name, phone  FROM person";
                SQLiteCommand cmd = new SQLiteCommand(sql, cn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Person obj = new Person()
                    {
                        IdPerson = Convert.ToInt32(dr["id"]),
                        Name = dr["name"].ToString(),
                        LastName = dr["last_name"].ToString(),
                        Phone = dr["phone"].ToString()
                    };
                    oLista.Add(obj);
                }
            }
            catch (Exception ex)
            {
                oLista = new List<Person>();
            }
            finally
            {
                cn.Close();
            }
            return oLista;

        }


        public bool Update(Person obj)
        {
            bool respuesta = true;
            SQLiteConnection cn = new SQLiteConnection(cadena);
            try
            {
                cn.Open();

                string sql = "UPDATE person SET name=@Name, last_name=@LastName, phone=@Phone WHERE id=@IdPerson";
                SQLiteCommand cmd = new SQLiteCommand(sql, cn);
                cmd.Parameters.AddWithValue("@IdPerson", obj.IdPerson);
                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@LastName", obj.LastName);
                cmd.Parameters.AddWithValue("@Phone", obj.Phone);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                respuesta = false;
            }
            finally
            {
                cn.Close();
            }
            return respuesta;
        }

        public bool Delete(Person obj)
        {
            bool respuesta = true;
            SQLiteConnection cn = new SQLiteConnection(cadena);
            try
            {
                cn.Open();

                string sql = "DELETE FROM person WHERE id=@IdPerson";
                SQLiteCommand cmd = new SQLiteCommand(sql, cn);
                cmd.Parameters.AddWithValue("@IdPerson", obj.IdPerson);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                respuesta = false;
            }
            finally
            {
                cn.Close();
            }
            return respuesta;
        }

    }
}
