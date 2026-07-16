using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Becas_3196323
{
    public class TipoBeca
    {
        public int IdTipo { get; set; }
        public string Nombre { get; set; }
        public decimal MontoMensual { get; set; }

        public string Display
        {
            get { return string.Format("{0} — ${1:0}/mes", Nombre, MontoMensual); }
        }
    }

    public class Aspirante
    {
        public string Dui { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Institucion { get; set; }
        public decimal Promedio { get; set; }
        public decimal IngresoFamiliar { get; set; }
        public int IdTipo { get; set; }
    }

    public static class DbHelper
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["SisBecas"].ConnectionString; }
        }

        public static List<TipoBeca> ObtenerTiposActivos()
        {
            var lista = new List<TipoBeca>();
            const string sql = "SELECT id_tipo, nombre, monto_mensual FROM tipos_beca WHERE activo = 1 ORDER BY id_tipo;";

            using (var cn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, cn))
            {
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new TipoBeca
                        {
                            IdTipo = dr.GetInt32(0),
                            Nombre = dr.GetString(1),
                            MontoMensual = dr.GetDecimal(2)
                        });
                    }
                }
            }
            return lista;
        }

        public static bool ExisteTipo(int idTipo)
        {
            const string sql = "SELECT COUNT(1) FROM tipos_beca WHERE id_tipo = @id AND activo = 1;";
            using (var cn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idTipo;
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static int InsertarAspirante(Aspirante a)
        {
            const string sql =
                "INSERT INTO aspirantes " +
                "(dui, nombres, apellidos, fecha_nacimiento, sexo, telefono, correo, " +
                " institucion_estudio, promedio, ingreso_familiar, id_tipo) " +
                "OUTPUT INSERTED.id_aspirante " +
                "VALUES (@dui, @nombres, @apellidos, @fecha_nacimiento, @sexo, @telefono, @correo, " +
                " @institucion, @promedio, @ingreso, @id_tipo);";

            using (var cn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@dui", SqlDbType.VarChar, 10).Value = a.Dui;
                cmd.Parameters.Add("@nombres", SqlDbType.VarChar, 60).Value = a.Nombres;
                cmd.Parameters.Add("@apellidos", SqlDbType.VarChar, 60).Value = a.Apellidos;
                cmd.Parameters.Add("@fecha_nacimiento", SqlDbType.Date).Value = a.FechaNacimiento;
                cmd.Parameters.Add("@sexo", SqlDbType.Char, 1).Value = a.Sexo;
                cmd.Parameters.Add("@telefono", SqlDbType.VarChar, 9).Value = a.Telefono;
                cmd.Parameters.Add("@correo", SqlDbType.VarChar, 80).Value =
                    (object)a.Correo ?? DBNull.Value;
                cmd.Parameters.Add("@institucion", SqlDbType.VarChar, 100).Value = a.Institucion;
                cmd.Parameters.Add("@promedio", SqlDbType.Decimal).Value = a.Promedio;
                cmd.Parameters.Add("@ingreso", SqlDbType.Decimal).Value = a.IngresoFamiliar;
                cmd.Parameters.Add("@id_tipo", SqlDbType.Int).Value = a.IdTipo;

                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
