using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoologico
{
    public class Gato : Animal
    {
        public Gato(string nome, int idade) : base(nome, idade)
        {
        }
        public override string emitirSom()
        {
            return "Miau Miau";
        }

        public override string ToString()
        {
            return ($"{base.ToString()}\n" +
                $"Espécie: Gato \n");
        }
    }
}
