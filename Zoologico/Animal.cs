using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoologico
{
    public abstract class Animal
    {
        private string nome;
        private int idade;

        public Animal(string nome, int idade)
        {
            this.nome = nome;
            this.idade = idade;
        }

        public string getNome()
        {
            return this.nome;
        } 


        public int getIdade()
        {
            return this.idade;
        }

        public abstract string emitirSom();

        public override string ToString()
        {
            return ($"Nome:{this.nome}\n" +
                $"Idade: {this.idade} \n");
        }
    }
}
