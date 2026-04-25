using GimnasioConsola.Database;
using GimnasioConsola.Repository;
using GimnasioConsola.Services;
using GimnasioConsola.Screens;

// Inyección de dependencias
DatabaseConfig database = new DatabaseConfig();
MiembroRepository repository = new MiembroRepository(database);
MiembroService service = new MiembroService(repository);
MenuScreen menu = new MenuScreen(service);

// Iniciar aplicación
menu.Mostrar();

// Evita que la consola se cierre
Console.ReadKey();
