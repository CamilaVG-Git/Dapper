using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Dapper.Presentation
{
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;

    public class Conexion
    {
        private string connectionString = @"Data Source=DESKTOP-C1BCJDN\CAMILA;Initial Catalog=DapperDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
    public class ProductoRepository
    {
        private Conexion conexion = new Conexion();

        public void Insertar(Producto producto)
        {
            using (var conn = conexion.GetConnection())
            {
                string sql = "INSERT INTO Productos (Nombre, Precio, Stock) VALUES (@Nombre, @Precio, @Stock)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                cmd.Parameters.AddWithValue("@Stock", producto.Stock);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar()
        {
            using (var conn = conexion.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Productos", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Actualizar(Producto producto)
        {
            using (var conn = conexion.GetConnection())
            {
                string sql = "UPDATE Productos SET Nombre=@Nombre, Precio=@Precio, Stock=@Stock WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Id", producto.Id);
                cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                cmd.Parameters.AddWithValue("@Stock", producto.Stock);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var conn = conexion.GetConnection())
            {
                string sql = "DELETE FROM Productos WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}