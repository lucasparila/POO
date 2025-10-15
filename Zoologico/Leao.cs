using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoologico
{
    internal class Leao : Animal
    {
        public Leao(string nome, int idade) : base(nome, idade)
        {
        }
        public override string emitirSom()
        {
            return "Rugido";
        }

        public override string ToString()
        {
            return ($"{base.ToString()}\n" +
                $"Espécie: Leao \n");
        }
    }
}
