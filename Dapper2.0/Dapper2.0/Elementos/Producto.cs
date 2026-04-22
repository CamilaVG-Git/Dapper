using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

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
        using (var db = conexion.GetConnection())
        {
            string sql = "INSERT INTO Productos (Nombre, Precio, Stock) VALUES (@Nombre, @Precio, @Stock)";
            db.Execute(sql, producto);
        }
    }
    public List<Producto> Listar()
    {
        using (var db = conexion.GetConnection())
        {
            string sql = "SELECT * FROM Productos";
            return db.Query<Producto>(sql).ToList();
        }
    }

    public void Actualizar(Producto producto)
    {
        using (var db = conexion.GetConnection())
        {
            string sql = "UPDATE Productos SET Nombre=@Nombre, Precio=@Precio, Stock=@Stock WHERE Id=@Id";
            db.Execute(sql, producto);
        }
    }

    public void Eliminar(int id)
    {
        using (var db = conexion.GetConnection())
        {
            string sql = "DELETE FROM Productos WHERE Id=@Id";
            db.Execute(sql, new { Id = id });
        }
    }
}

