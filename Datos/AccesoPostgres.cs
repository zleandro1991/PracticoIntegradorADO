using Npgsql;
using PracticoIntegrador.Dominio;

namespace PracticoIntegrador.Datos;

public class AccesoPostgres : IAccesoDatos
{   
    private string connectionString =
        "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=practico";

    public void CrearEstructura()
    {
        using var cn = new NpgsqlConnection(connectionString);
        cn.Open();

        using var cmd = cn.CreateCommand();

        Console.WriteLine("Creando tablas...");

        // 1. categorias
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS categorias (
            id SERIAL PRIMARY KEY,
            nombre VARCHAR(100) NOT NULL
            );";
        cmd.ExecuteNonQuery();

        // 2. clientes
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS clientes (
            id SERIAL PRIMARY KEY,
            nombre VARCHAR(100) NOT NULL,
            email VARCHAR(150) NOT NULL
            );";
        cmd.ExecuteNonQuery();

        // 3. productos
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS productos (
            id SERIAL PRIMARY KEY,
            nombre VARCHAR(150) NOT NULL,
            precio DECIMAL(12,2) NOT NULL,
            stock INT NOT NULL,
            categoria_id INT NOT NULL
            );";
        cmd.ExecuteNonQuery();

        // 4. pedidos
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS pedidos (
            id SERIAL PRIMARY KEY,
            cliente_id INT NOT NULL,
            fecha TIMESTAMP NOT NULL
            );";
        cmd.ExecuteNonQuery();

        // 5. detalle_pedido
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS detalle_pedido (
            pedido_id INT NOT NULL,
            producto_id INT NOT NULL,
            cantidad INT NOT NULL,
            precio_unitario DECIMAL(12,2) NOT NULL,
            PRIMARY KEY (pedido_id, producto_id)
            );";
        cmd.ExecuteNonQuery();

        Console.WriteLine("Tablas creadas correctamente.");
    }

    public void InsertarDatosPrueba()
    {
        using var cn = new NpgsqlConnection(connectionString);
        cn.Open();

        using var tx = cn.BeginTransaction();
        using var cmd = cn.CreateCommand();
        cmd.Transaction = tx;

        try
        {
            Console.WriteLine("RF3 — Insertar datos de prueba");

            // LIMPIAR TODO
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

            // RESET IDs (PostgreSQL)
            cmd.CommandText = @"
            ALTER SEQUENCE categorias_id_seq RESTART WITH 1;
            ALTER SEQUENCE clientes_id_seq RESTART WITH 1;
            ALTER SEQUENCE productos_id_seq RESTART WITH 1;
            ALTER SEQUENCE pedidos_id_seq RESTART WITH 1;
        ";
            cmd.ExecuteNonQuery();

            // CATEGORIAS
            cmd.CommandText = "INSERT INTO categorias(nombre) VALUES ('Electrónica') RETURNING id;";
            int cat1 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.CommandText = "INSERT INTO categorias(nombre) VALUES ('Libros') RETURNING id;";
            int cat2 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.CommandText = "INSERT INTO categorias(nombre) VALUES ('Hogar') RETURNING id;";
            int cat3 = Convert.ToInt32(cmd.ExecuteScalar());

            // PRODUCTOS (ORDEN EXACTO PDF)
            cmd.CommandText = $"INSERT INTO productos(nombre,precio,stock,categoria_id) VALUES ('Notebook 14\"',850000,10,{cat1})";
            cmd.ExecuteNonQuery();

            cmd.CommandText = $"INSERT INTO productos(nombre,precio,stock,categoria_id) VALUES ('Mouse inalámbrico',12000,50,{cat1})";
            cmd.ExecuteNonQuery();

            cmd.CommandText = $"INSERT INTO productos(nombre,precio,stock,categoria_id) VALUES ('Teclado mecánico',35000,30,{cat1})";
            cmd.ExecuteNonQuery();

            cmd.CommandText = $"INSERT INTO productos(nombre,precio,stock,categoria_id) VALUES ('Clean Code',28000,20,{cat2})";
            cmd.ExecuteNonQuery();

            cmd.CommandText = $"INSERT INTO productos(nombre,precio,stock,categoria_id) VALUES ('Lámpara LED escritorio',15000,15,{cat3})";
            cmd.ExecuteNonQuery();

            // CLIENTES
            cmd.CommandText = "INSERT INTO clientes(nombre,email) VALUES ('Juan','juan@mail.com') RETURNING id;";
            int cli1 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.CommandText = "INSERT INTO clientes(nombre,email) VALUES ('Ana','ana@mail.com') RETURNING id;";
            int cli2 = Convert.ToInt32(cmd.ExecuteScalar());

            // PEDIDOS
            cmd.CommandText = $"INSERT INTO pedidos(cliente_id,fecha) VALUES ({cli1},NOW()) RETURNING id;";
            int ped1 = Convert.ToInt32(cmd.ExecuteScalar());

            cmd.CommandText = $"INSERT INTO pedidos(cliente_id,fecha) VALUES ({cli2},NOW()) RETURNING id;";
            int ped2 = Convert.ToInt32(cmd.ExecuteScalar());

            // DETALLE PEDIDO (como PDF)
            cmd.CommandText = $"INSERT INTO detalle_pedido VALUES ({ped1},2,2,12000)";
            cmd.ExecuteNonQuery();

            cmd.CommandText = $"INSERT INTO detalle_pedido VALUES ({ped1},1,1,850000)";
            cmd.ExecuteNonQuery();

            cmd.CommandText = $"INSERT INTO detalle_pedido VALUES ({ped1},3,1,35000)";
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
        using var cn = new NpgsqlConnection(connectionString);
        cn.Open();

        using var tx = cn.BeginTransaction();
        using var cmd = cn.CreateCommand();
        cmd.Transaction = tx;

        try
        {
            Console.WriteLine("RF4 — Ejecutar operaciones (C1, C2, U1, D1)");

            // =========================
            // C1
            // =========================
            Console.WriteLine("\n[C1] Productos con su categoría:");

            cmd.CommandText = @"
            SELECT p.id, p.nombre, p.precio, c.nombre
            FROM productos p
            INNER JOIN categorias c ON c.id = p.categoria_id
            ORDER BY p.id
        ";

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine(
                        $"#{reader.GetInt32(0)} {reader.GetString(1)} — ${reader.GetDecimal(2).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)} [{reader.GetString(3)}]"
                    );
                }
            }

            // =========================
            // C2
            // =========================
            Console.WriteLine("\n[C2] Detalle y total del pedido #1:");

            cmd.CommandText = @"
            SELECT p.nombre, d.cantidad, d.precio_unitario
            FROM detalle_pedido d
            INNER JOIN productos p ON p.id = d.producto_id
            WHERE d.pedido_id = 1
            ORDER BY p.nombre
        ";

            using (var reader = cmd.ExecuteReader())
            {
                decimal total = 0;

                while (reader.Read())
                {
                    string nombre = reader.GetString(0);
                    int cant = reader.GetInt32(1);
                    decimal precio = reader.GetDecimal(2);

                    decimal subtotal = cant * precio;
                    total += subtotal;

                    Console.WriteLine($"{nombre} x{cant} @ $" +
                                        $"{precio.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)} = $" +
                                        $"{subtotal.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}"
                                        );
                }

                Console.WriteLine($"TOTAL pedido #1: $" +
                                    $"{total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}"
                                    );
            }

            // =========================
            // U1
            // =========================
            cmd.CommandText = @"
            UPDATE productos
            SET precio = precio * 1.10
            WHERE categoria_id = 1
        ";

            int filasUpdate = cmd.ExecuteNonQuery();
            Console.WriteLine($"\n[U1] Subí 10% precios de categoría #1 -> {filasUpdate} filas.");

            // =========================
            // D1
            // =========================
            cmd.CommandText = @"
            DELETE FROM detalle_pedido
            WHERE pedido_id = 1 AND producto_id = 1
        ";

            int filasDelete = cmd.ExecuteNonQuery();
            Console.WriteLine($"[D1] Borré línea (pedido 1, producto 2) -> {filasDelete} filas.");

            tx.Commit();

            Console.WriteLine("\nOperaciones confirmadas (commit).");
        }
        catch (Exception ex)
        {
            tx.Rollback();
            Console.WriteLine("Error: " + ex.Message);
        }
    }
    public void DemostrarRollback()
    {
        using var cn = new NpgsqlConnection(connectionString);
        cn.Open();

        using var tx = cn.BeginTransaction();
        using var cmd = cn.CreateCommand();
        cmd.Transaction = tx;

        decimal antes = 0;

        try
        {
            Console.WriteLine("\nRF5 — Demostrar rollback");

            cmd.CommandText = "SELECT precio FROM productos WHERE id = 1";
            antes = Convert.ToDecimal(cmd.ExecuteScalar());

            Console.WriteLine(
                $"Precio del producto #1 ANTES: $" +
                $"{antes.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}"
            );

            cmd.CommandText = "UPDATE productos SET precio = 1 WHERE id = 1";
            cmd.ExecuteNonQuery();

            Console.WriteLine("UPDATE aplicado (precio -> 1) dentro de la transacción.");

            throw new Exception("Error simulado: algo salió mal.");
        }
        catch (Exception ex)
        {
            tx.Rollback();
            Console.WriteLine($"Excepción capturada -> ROLLBACK. ({ex.Message})");
        }

        cmd.CommandText = "SELECT precio FROM productos WHERE id = 1";
        decimal despues = Convert.ToDecimal(cmd.ExecuteScalar());

        Console.WriteLine(
            $"Precio del producto #1 DESPUÉS: $" +
            $"{despues.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}"
        );

        if (antes == despues)
        {
            Console.WriteLine("OK: el rollback funcionó, el dato NO cambió.");
        }
    }

}