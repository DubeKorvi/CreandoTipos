using System;
using CreandoTipos;

namespace CrearCharacter
{


    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Creando Nuestro Heroe ---");

            Hero myHero = new Hero();

            myHero.Name = "KORVIRUZ";
            myHero.Health = 200;
            myHero.Class = CharacterClass.Archer; 

            myHero.DisplayInfo();
        }
    }
}
