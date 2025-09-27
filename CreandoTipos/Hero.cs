using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreandoTipos
{
    public class Hero
    {
        public string Name;
        public int Health;
        public CharacterClass Class; //TODO Aqui Usamos el Enum

        public void DisplayInfo()
        {
            Console.WriteLine($"Hero: {Name}" +
                $" Vida: {Health}" +
                $" Clase: {Class} ");
        }
    }
}
