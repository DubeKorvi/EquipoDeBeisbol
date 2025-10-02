using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipoDeBeisbol
{
    public class Jugador
    {
        //public List<string> Roster;

        public string Nombre { get; set; }
        public int Numero { get; set; }
        public PosicionDeBeisbol Posicion { get; set; }
        public int Hits { get; set; }
        public int AtBats { get; set; }


        public Jugador(String Nommbre,int Numero,PosicionDeBeisbol Posicion, int Hits, int AtBats)
        {
            this.Nombre = Nombre;
            this.Numero = Numero;
            this.Posicion = Posicion;
            this.Hits = Hits;
            this.AtBats = AtBats;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Nombre: {Nombre}, Numero: {Numero}, Posicion: {Posicion}, Hits: {Hits}, AtBats: {AtBats}");
        }
    }
}
