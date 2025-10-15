using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoologico
{
    public class Cachorro : Animal
    {   
        
        public Cachorro(string nome, int idade) : base(nome, idade) 
        {
        }
        public override string emitirSom()
        {
            return "Au Au";
        }

        public override string ToString()
        {
            return ($"{base.ToString()}\n" +
                $"Espécie: Cachorro \n");
        }
    }
}
