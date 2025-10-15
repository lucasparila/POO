using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVeiculos
{
    public class Veiculo
    {
        private string marca;
        private string modelo;
        private int ano;

        public string getMarca()
        {
            return this.marca;
        }
        public void setMarca(string marca)
        {
            this.marca = marca;
        }

        public string getModelo()
        {
            return this.modelo;
        }
        
        public void setModelo(string modelo)
        {
            this.modelo = modelo;
        }

        public int getAno()
        {
            return this.ano;
        }

        public void setAno(int ano)
        {
            this.ano = ano;
        }

        public virtual void exibirInformacoes()
        {
            Console.WriteLine("Marca: " + this.marca);
            Console.WriteLine("Modelo: " + this.modelo);
            Console.WriteLine("Ano: " + this.ano);
        }
    }
}
