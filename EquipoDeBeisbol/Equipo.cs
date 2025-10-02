using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipoDeBeisbol
{
    public class Equipo
    {
         public string NombreDelEquipo { get; set; }
        private List<Jugador> Roster;
        public Equipo(string NombreDelEquipo)
        {
            this.NombreDelEquipo = NombreDelEquipo;
            Roster = new List<Jugador>();
        }

        public void AgregarJugador(Jugador jugadorParaAgregar)
        {
            Roster.Add(jugadorParaAgregar);
            Console.WriteLine($"Jugador {jugadorParaAgregar.Nombre}, Agregado Al Equipo {NombreDelEquipo}");
        }

        public void MostrarRoster()
        {
            Console.WriteLine($"\n=== ROSTER DEL EQUIPO: {NombreDelEquipo.ToUpper()} ===");

            if (Roster.Count == 0)
            {
                Console.WriteLine("El roster está vacío");
                return;
            }

            Console.WriteLine($"Total de jugadores: {Roster.Count}");
            Console.WriteLine("----------------------------------------");

            foreach (Jugador jugador in Roster)
            {
                jugador.DisplayInfo(); // Llama a DisplayInfo() de cada jugador
            }

            Console.WriteLine("----------------------------------------\n");
        }
    }
}
