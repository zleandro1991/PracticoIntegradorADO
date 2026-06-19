using MySqlConnector;
using PracticoIntegrador.Dominio;

namespace PracticoIntegrador.Datos;

public class AccesoMySql : IAccesoDatos
{
    private string connectionString =
        "Server=localhost;Port=3307;User=root;Password=Curso.NET2026;";

    public void CrearEstructura()
    {
        using var cn = new MySqlConnection(connectionString);
        cn.Open();

        using var cmd = cn.CreateCommand();

        Console.WriteLine("RF2 — Crear estructura");

        // 1) Crear DB 
        cmd.CommandText = "CREATE DATABASE IF NOT EXISTS practico;";
        cmd.ExecuteNonQuery();

        // 2) Cambiar contexto a la DB creada
        cn.ChangeDatabase("practico");

        // 3) Reset seguro de tablas (FK safe)
        cmd.CommandText = @"
        SET FOREIGN_KEY_CHECKS = 0;

        DROP TABLE IF EXISTS detalle_pedido;
        DROP TABLE IF EXISTS pedidos;
        DROP TABLE IF EXISTS productos;
        DROP TABLE IF EXISTS clientes;
        DROP TABLE IF EXISTS categorias;

            SET FOREIGN_KEY_CHECKS = 1;
        ";
        cmd.ExecuteNonQuery();

        // 4) Crear tablas
        cmd.CommandText = @"
        CREATE TABLE categorias(
            id INT AUTO_INCREMENT PRIMARY KEY,
            nombre VARCHAR(100) NOT NULL
        );

        CREATE TABLE clientes(
            id INT AUTO_INCREMENT PRIMARY KEY,
            nombre VARCHAR(100) NOT NULL,
            email VARCHAR(150) NOT NULL
        );

        CREATE TABLE productos(
            id INT AUTO_INCREMENT PRIMARY KEY,
            nombre VARCHAR(150) NOT NULL,
            precio DECIMAL(12,2) NOT NULL,
            stock INT NOT NULL,
            categoria_id INT NOT NULL
        );

        CREATE TABLE pedidos(
            id INT AUTO_INCREMENT PRIMARY KEY,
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
        cmd.ExecuteNonQuery();

        Console.WriteLine("Estructura creada correctamente.");
    }

    public void InsertarDatosPrueba()
    {
        using var cn = new MySqlConnection(connectionString);
        cn.Open();

        cn.ChangeDatabase("practico");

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

            // Categorías
            cmd.CommandText = @"
            INSERT INTO categorias(nombre)
            VALUES(@n);

            SELECT LAST_INSERT_ID();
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

            // Productos
            cmd.CommandText = @"
            INSERT INTO productos(nombre,precio,stock,categoria_id)
            VALUES(@n,@p,@s,@c);
            ";

            void InsertProd(string n, decimal p, int s, int c)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@n", n);
                cmd.Parameters.AddWithValue("@p", p);
                cmd.Parameters.AddWithValue("@s", s);
                cmd.Parameters.AddWithValue("@c", c);
                cmd.ExecuteNonQuery();
            }

            InsertProd("Notebook 14\"", 850000, 10, cat1);
            InsertProd("Mouse inalámbrico", 12000, 50, cat1);
            InsertProd("Teclado mecánico", 35000, 30, cat1);
            InsertProd("Clean Code", 28000, 20, cat2);
            InsertProd("Lámpara LED escritorio", 15000, 15, cat3);

            // Clientes
            cmd.CommandText = @"
            INSERT INTO clientes(nombre,email)
            VALUES(@n,@e);

            SELECT LAST_INSERT_ID();
            ";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Juan");
            cmd.Parameters.AddWithValue("@e", "juan@mail.com");
            int cli1 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@n", "Ana");
            cmd.Parameters.AddWithValue("@e", "ana@mail.com");
            int cli2 = Convert.ToInt32(cmd.ExecuteScalar());

            // Pedidos
            cmd.CommandText = @"
            INSERT INTO pedidos(cliente_id,fecha)
            VALUES(@c,NOW());

            SELECT LAST_INSERT_ID();
            ";

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@c", cli1);
            int ped1 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@c", cli2);
            int ped2 = Convert.ToInt32(cmd.ExecuteScalar());

            // Detalle
            cmd.CommandText = @"
            INSERT INTO detalle_pedido(pedido_id,producto_id,cantidad,precio_unitario)
            VALUES(@p,@pr,@c,@pu);
            ";

            void AddDetalle(int p, int pr, int c, decimal pu)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@p", p);
                cmd.Parameters.AddWithValue("@pr", pr);
                cmd.Parameters.AddWithValue("@c", c);
                cmd.Parameters.AddWithValue("@pu", pu);
                cmd.ExecuteNonQuery();
            }

            AddDetalle(ped1, 2, 2, 12000);
            AddDetalle(ped1, 1, 1, 850000);
            AddDetalle(ped1, 3, 1, 35000);

            tx.Commit();
            Console.WriteLine("Datos insertados (commit).");
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void EjecutarOperaciones()
    {
        using var cn = new MySqlConnection(connectionString);
        cn.Open();
        cn.ChangeDatabase("practico");

        using var tx = cn.BeginTransaction();
        using var cmd = cn.CreateCommand();
        cmd.Transaction = tx;

        Console.WriteLine("RF4 — Ejecutar operaciones");

        // C1
        cmd.CommandText = @"
        SELECT p.id, p.nombre, p.precio, c.nombre
        FROM productos p
        INNER JOIN categorias c ON c.id = p.categoria_id;
        ";

        using (var r = cmd.ExecuteReader())
        {
            Console.WriteLine("\n[C1]");
            while (r.Read())
                Console.WriteLine($"#{r.GetInt32(0)} {r.GetString(1)} - {r.GetDecimal(2)} [{r.GetString(3)}]");
        }

        // C2
        decimal total = 0;

        cmd.CommandText = @"
        SELECT p.nombre, d.cantidad, d.precio_unitario
        FROM detalle_pedido d
        INNER JOIN productos p ON p.id = d.producto_id
        WHERE d.pedido_id = 1;
        ";

        using (var r = cmd.ExecuteReader())
        {
            Console.WriteLine("\n[C2]");
            while (r.Read())
            {
                var sub = r.GetInt32(1) * r.GetDecimal(2);
                total += sub;
                Console.WriteLine($"{r.GetString(0)} x{r.GetInt32(1)} = {sub}");
            }
        }

        Console.WriteLine($"TOTAL: {total}");

        // U1
        cmd.CommandText = "UPDATE productos SET precio = precio * 1.10 WHERE categoria_id = 1;";
        Console.WriteLine($"U1 filas: {cmd.ExecuteNonQuery()}");

        // D1
        cmd.CommandText = "DELETE FROM detalle_pedido WHERE pedido_id = 1 AND producto_id = 2;";
        Console.WriteLine($"D1 filas: {cmd.ExecuteNonQuery()}");

        tx.Commit();
        Console.WriteLine("Commit OK");
    }

    public void DemostrarRollback()
    {
        using var cn = new MySqlConnection(connectionString);
        cn.Open();
        cn.ChangeDatabase("practico");

        Console.WriteLine("RF5 — Rollback");

        decimal antes;

        // 1. Leer ANTES con comando separado
        using (var cmd1 = cn.CreateCommand())
        {
            cmd1.CommandText = "SELECT precio FROM productos WHERE id = 1";
            antes = Convert.ToDecimal(cmd1.ExecuteScalar());
        }

        Console.WriteLine($"ANTES: {antes}");

        using (var tx = cn.BeginTransaction())
        {
            try
            {
                // 2. UPDATE dentro de la transacción
                using (var cmd2 = cn.CreateCommand())
                {
                    cmd2.Transaction = tx;
                    cmd2.CommandText = "UPDATE productos SET precio = 1 WHERE id = 1";
                    cmd2.ExecuteNonQuery();
                }

                // 3. Forzar error
                throw new Exception("Error simulado");
            }
            catch
            {
                tx.Rollback();
                Console.WriteLine("ROLLBACK ejecutado");
            }
        }

        // 4. Leer DESPUÉS con comando nuevo (SIN transacción)
        decimal despues;

        using (var cmd3 = cn.CreateCommand())
        {
            cmd3.CommandText = "SELECT precio FROM productos WHERE id = 1";
            despues = Convert.ToDecimal(cmd3.ExecuteScalar());
        }

        Console.WriteLine($"DESPUÉS: {despues}");

        if (antes == despues)
            Console.WriteLine("OK rollback funcionó");
    }
}