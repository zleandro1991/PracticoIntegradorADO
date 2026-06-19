using Microsoft.Data.SqlClient;
using PracticoIntegrador.Dominio;
using System.Globalization;

namespace PracticoIntegrador.Datos;

public class AccesoSqlServer : IAccesoDatos
{
    private string connectionString =
        "Server=localhost,1433;Database=master;User Id=sa;Password=Curso.NET2026;TrustServerCertificate=True;";

    private string connectionPracto =
        "Server=localhost,1433;Database=practico;User Id=sa;Password=Curso.NET2026;TrustServerCertificate=True;";

    public void CrearEstructura()
    {
        using var cn = new SqlConnection(connectionString);
        cn.Open();

        Console.WriteLine("Creando base de datos...");

        var sqlDb = @"
            IF DB_ID('practico') IS NULL
            CREATE DATABASE practico;
            ";

        using (var cmd = new SqlCommand(sqlDb, cn))
        {
            cmd.ExecuteNonQuery();
        }

        Console.WriteLine("Base 'practico' creada o existente.");

        using var cn2 = new SqlConnection(connectionPracto);
        cn2.Open();

        using var cmd2 = cn2.CreateCommand();

        Console.WriteLine("Creando tablas...");

        cmd2.CommandText = @"
            IF OBJECT_ID('detalle_pedido') IS NOT NULL DROP TABLE detalle_pedido;
            IF OBJECT_ID('pedidos') IS NOT NULL DROP TABLE pedidos;
            IF OBJECT_ID('productos') IS NOT NULL DROP TABLE productos;
            IF OBJECT_ID('clientes') IS NOT NULL DROP TABLE clientes;
            IF OBJECT_ID('categorias') IS NOT NULL DROP TABLE categorias;
            ";
        cmd2.ExecuteNonQuery();

        cmd2.CommandText = @"
            CREATE TABLE categorias(
            id INT IDENTITY(1,1) PRIMARY KEY,
            nombre VARCHAR(100) NOT NULL
            );

            CREATE TABLE clientes(
            id INT IDENTITY(1,1) PRIMARY KEY,
            nombre VARCHAR(100) NOT NULL,
            email VARCHAR(150) NOT NULL
            );

            CREATE TABLE productos(
            id INT IDENTITY(1,1) PRIMARY KEY,
            nombre VARCHAR(150) NOT NULL,
            precio DECIMAL(12,2) NOT NULL,
            stock INT NOT NULL,
            categoria_id INT NOT NULL
            );

            CREATE TABLE pedidos(
            id INT IDENTITY(1,1) PRIMARY KEY,
            cliente_id INT NOT NULL,
            fecha DATETIME NOT NULL
            );

            CREATE TABLE detalle_pedido(
            pedido_id INT NOT NULL,
            producto_id INT NOT NULL,
            cantidad INT NOT NULL,
            precio_unitario DECIMAL(12,2) NOT NULL,
            PRIMARY KEY(pedido_id, producto_id)
            );
            ";

        cmd2.ExecuteNonQuery();

        Console.WriteLine("Tablas creadas correctamente.");
    }

    public void InsertarDatosPrueba()
    {
        using var cn = new SqlConnection(connectionPracto);
        cn.Open();

        using var tx = cn.BeginTransaction();
        using var cmd = cn.CreateCommand();
        cmd.Transaction = tx;

        try
        {
            Console.WriteLine("RF3 — Insertar datos de prueba");

            cmd.CommandText = "DELETE FROM detalle_pedido";
            cmd.ExecuteNonQuery();
            cmd.CommandText = "DELETE FROM pedidos";
            cmd.ExecuteNonQuery();
            cmd.CommandText = "DELETE FROM productos";
            cmd.ExecuteNonQuery();
            cmd.CommandText = "DELETE FROM clientes";
            cmd.ExecuteNonQuery();
            cmd.CommandText = "DELETE FROM categorias";
            cmd.ExecuteNonQuery();

            // CATEGORÍAS
            cmd.CommandText = @"
            INSERT INTO categorias(nombre)
            VALUES(@n);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Electrónica");
            int cat1 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Libros");
            int cat2 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Hogar");
            int cat3 = Convert.ToInt32(cmd.ExecuteScalar());

            // PRODUCTOS
            cmd.CommandText = @"
            INSERT INTO productos(nombre,precio,stock,categoria_id)
            VALUES(@n,@p,@s,@c);
            ";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Notebook 14\"");
            cmd.Parameters.AddWithValue("@p", 850000);
            cmd.Parameters.AddWithValue("@s", 10);
            cmd.Parameters.AddWithValue("@c", cat1);
            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Mouse inalámbrico");
            cmd.Parameters.AddWithValue("@p", 12000);
            cmd.Parameters.AddWithValue("@s", 50);
            cmd.Parameters.AddWithValue("@c", cat1);
            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Teclado mecánico");
            cmd.Parameters.AddWithValue("@p", 35000);
            cmd.Parameters.AddWithValue("@s", 30);
            cmd.Parameters.AddWithValue("@c", cat1);
            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Clean Code");
            cmd.Parameters.AddWithValue("@p", 28000);
            cmd.Parameters.AddWithValue("@s", 20);
            cmd.Parameters.AddWithValue("@c", cat2);
            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Lámpara LED escritorio");
            cmd.Parameters.AddWithValue("@p", 15000);
            cmd.Parameters.AddWithValue("@s", 15);
            cmd.Parameters.AddWithValue("@c", cat3);
            cmd.ExecuteNonQuery();

            // CLIENTES
            cmd.CommandText = @"
            INSERT INTO clientes(nombre,email)
            VALUES(@n,@e);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Juan");
            cmd.Parameters.AddWithValue("@e", "juan@mail.com");
            int cli1 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Ana");
            cmd.Parameters.AddWithValue("@e", "ana@mail.com");
            int cli2 = Convert.ToInt32(cmd.ExecuteScalar());

            // PEDIDOS
            cmd.CommandText = @"
            INSERT INTO pedidos(cliente_id,fecha)
            VALUES(@c,GETDATE());

            SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@c", cli1);
            int ped1 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@c", cli2);
            int ped2 = Convert.ToInt32(cmd.ExecuteScalar());

            // DETALLE
            cmd.CommandText = @"
            INSERT INTO detalle_pedido
            VALUES(@p,@pr,@c,@pu);
            ";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@p", ped1);
            cmd.Parameters.AddWithValue("@pr", 2);
            cmd.Parameters.AddWithValue("@c", 2);
            cmd.Parameters.AddWithValue("@pu", 12000);
            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@p", ped1);
            cmd.Parameters.AddWithValue("@pr", 1);
            cmd.Parameters.AddWithValue("@c", 1);
            cmd.Parameters.AddWithValue("@pu", 850000);
            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@p", ped1);
            cmd.Parameters.AddWithValue("@pr", 3);
            cmd.Parameters.AddWithValue("@c", 1);
            cmd.Parameters.AddWithValue("@pu", 35000);
            cmd.ExecuteNonQuery();

            tx.Commit();

            Console.WriteLine("Datos de prueba insertados (commit).");
        }
        catch (Exception ex)
        {
            tx.Rollback();
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    public void EjecutarOperaciones()
    {
        using var cn = new SqlConnection(connectionPracto);
        cn.Open();

        using var tx = cn.BeginTransaction();
        using var cmd = cn.CreateCommand();
        cmd.Transaction = tx;

        Console.WriteLine("RF4 — Ejecutar operaciones (C1, C2, U1, D1)");

        // C1
        Console.WriteLine("\n[C1] Productos con su categoría:");

        cmd.CommandText = @"
        SELECT p.id, p.nombre, p.precio, c.nombre
        FROM productos p
        INNER JOIN categorias c ON c.id = p.categoria_id
        ORDER BY p.id;
        ";

        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                Console.WriteLine($"#{r.GetInt32(0)} {r.GetString(1)} — ${r.GetDecimal(2):0.00} [{r.GetString(3)}]");
            }
        }

        // C2
        Console.WriteLine("\n[C2] Detalle y total del pedido #1:");

        cmd.CommandText = @"
        SELECT p.nombre, d.cantidad, d.precio_unitario
        FROM detalle_pedido d
        INNER JOIN productos p ON p.id = d.producto_id
        WHERE d.pedido_id = 1;
        ";

        decimal total = 0;

        using (var r = cmd.ExecuteReader())
        {
            while (r.Read())
            {
                var nombre = r.GetString(0);
                var cant = r.GetInt32(1);
                var precio = r.GetDecimal(2);

                var sub = cant * precio;
                total += sub;

                Console.WriteLine($"{nombre} x{cant} @ ${precio:0.00} = ${sub:0.00}");
            }
        }

        Console.WriteLine($"TOTAL pedido #1: ${total:0.00}");

        // U1
        cmd.CommandText = @"
        UPDATE productos
        SET precio = precio * 1.10
        WHERE categoria_id = 1;
        ";

        var filas = cmd.ExecuteNonQuery();
        Console.WriteLine($"\n[U1] Subí 10% precios de categoría #1 -> {filas} filas.");

        // D1
        cmd.CommandText = @"
        DELETE FROM detalle_pedido
        WHERE pedido_id = 1 AND producto_id = 2;
        ";

        var del = cmd.ExecuteNonQuery();
        Console.WriteLine($"[D1] Borré línea -> {del} filas.");

        tx.Commit();
        Console.WriteLine("\nOperaciones confirmadas (commit).");
    }

    public void DemostrarRollback()
    {
        using var cn = new SqlConnection(connectionPracto);
        cn.Open();

        using var tx = cn.BeginTransaction();
        using var cmd = cn.CreateCommand();
        cmd.Transaction = tx;

        Console.WriteLine("\nRF5 — Demostrar rollback");

        cmd.CommandText = "SELECT precio FROM productos WHERE id = 1";
        var antes = Convert.ToDecimal(cmd.ExecuteScalar());

        Console.WriteLine($"Precio ANTES: ${antes:0.00}");

        cmd.CommandText = "UPDATE productos SET precio = 1 WHERE id = 1";
        cmd.ExecuteNonQuery();

        Console.WriteLine("UPDATE aplicado");

        try
        {
            throw new Exception("Error simulado");
        }
        catch (Exception ex)
        {
            tx.Rollback();
            Console.WriteLine($"ROLLBACK -> {ex.Message}");
        }

        cmd.CommandText = "SELECT precio FROM productos WHERE id = 1";
        var despues = Convert.ToDecimal(cmd.ExecuteScalar());

        Console.WriteLine($"Precio DESPUÉS: ${despues:0.00}");

        if (antes == despues)
            Console.WriteLine("OK rollback funcionó");
    }
}