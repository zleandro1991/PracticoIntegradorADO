using PracticoIntegrador.Datos;

Console.WriteLine("1 - PostgreSQL");
Console.WriteLine("2 - SQL Server");
Console.WriteLine("3 - MySQL");

Console.Write("Elegí un motor: ");

string input = Console.ReadLine()!;
Console.WriteLine();

if (!int.TryParse(input, out int opcion))
{
    Console.WriteLine("Tenés que escribir 1, 2 o 3");
    return;
}

Motor motor = (Motor)opcion;

IAccesoDatos acceso = FabricaDeMotor.Crear(motor);

string nombreMotor = motor switch
{
    Motor.PostgreSql => "PostgreSQL",
    Motor.SqlServer => "SQL Server",
    Motor.MySql => "MySQL",
    _ => "Desconocido"
};

Console.WriteLine($"===== MOTOR: {nombreMotor} =====");

acceso.CrearEstructura();
acceso.InsertarDatosPrueba();
acceso.EjecutarOperaciones();
acceso.DemostrarRollback();

Console.WriteLine($"===== FIN ({nombreMotor}) =====");

Console.WriteLine();