using System;

namespace EquipoDeBeisbol
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Crear el equipo
            Equipo tigresDelLicey = new Equipo("Tigres del Licey");

            // Crear jugadores
            Jugador jugador1 = new Jugador("Pedro Martínez", 45, PosicionDeBeisbol.Pitcher, 0, 0);
            Jugador jugador2 = new Jugador("Vladimir Guerrero", 27, PosicionDeBeisbol.JardineroDerecho, 150, 450);
            Jugador jugador3 = new Jugador("Robinson Canó", 24, PosicionDeBeisbol.SegundaBase, 180, 500);
            Jugador jugador4 = new Jugador("Yadier Molina", 4, PosicionDeBeisbol.Catcher, 120, 400);

            // Agregar jugadores al roster
            tigresDelLicey.AgregarJugador(jugador1);
            tigresDelLicey.AgregarJugador(jugador2);
            tigresDelLicey.AgregarJugador(jugador3);
            tigresDelLicey.AgregarJugador(jugador4);

            // Mostrar el roster completo
            tigresDelLicey.MostrarRoster();

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }



}