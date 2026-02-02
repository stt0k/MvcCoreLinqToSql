using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEnfermos
    {
        private DataTable tablaEnfermos;
        private SqlConnection cn;
        private SqlCommand com;
        public RepositoryEnfermos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Encrypt=True;Trust Server Certificate=True";
            string sql = "select * from ENFERMO";
            cn = new SqlConnection(@"Data Source=LOCALHOST\\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True");
            com = new SqlCommand();
            com.Connection = cn;
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            tablaEnfermos = new DataTable();
            ad.Fill(tablaEnfermos);
        }

        public List<Enfermo> GetEnfermos()
        {
            List<Enfermo> enfermos = new List<Enfermo>();
            var consulta = from datos in tablaEnfermos.AsEnumerable() select datos;

            foreach (var row in consulta)
            {
                Enfermo enf = new Enfermo();
                enf.Inscripcion = row.Field<string>("INSCRIPCION");
                enf.Apellido = row.Field<string>("APELLIDO");
                enf.Direccion = row.Field<string>("DIRECCION");
                enf.Fecha_Nac = row.Field<DateTime>("FECHA_NAC");
                enf.S = row.Field<string>("S");
                enf.Nss = row.Field<string>("NSS");
                enfermos.Add(enf);
            }
            return enfermos;
        }

        public Enfermo FindEnfermo(string inscripcion)
        {
            var consulta = from datos in tablaEnfermos.AsEnumerable()
                           where datos.Field<string>("INSCRIPCION") == inscripcion select datos;
            if (consulta.Count() == 0)
            {
                return null;
            }
            else
            {
                var row = consulta.First();
                Enfermo enfermo = new Enfermo();
                enfermo.Inscripcion = row.Field<string>("INSCRIPCION");
                enfermo.Apellido = row.Field<string>("APELLIDO");
                enfermo.Direccion = row.Field<string>("DIRECCION");
                enfermo.Fecha_Nac = row.Field<DateTime>("FECHA_NAC");
                enfermo.S = row.Field<string>("S");
                enfermo.Nss = row.Field<string>("NSS");
                return enfermo;
            }
        }

        public async Task DeleteEnfermo(string inscripcion)
        {
            string sql = "DELETE from ENFERMO where INSCRIPCION = @inscripcion";
            com.Parameters.AddWithValue("@inscripcion", inscripcion);
            com.CommandType = CommandType.Text;
            com.CommandText = sql;

            await cn.OpenAsync();
            await com.ExecuteNonQueryAsync();
            await cn.CloseAsync();
            com.Parameters.Clear();
        }
    }
}
