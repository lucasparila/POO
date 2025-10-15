using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioAula
{
    internal class Endereco
    {
        public string logradouro;
        public int numero;
        public string bairro = String.Empty;
        public string? complemento; 
        public string cidade;
        public string estado;
        public string cep;
        public string pais = String.Empty;

        public Endereco(string logradouro, int numero, string bairro, string? complemento, string cidade, string estado, string cep, string pais)
        {
            this.logradouro = logradouro;
            this.numero = numero;
            this.bairro = bairro;
            this.complemento = complemento;
            this.cidade = cidade;
            this.estado = estado;
            this.cep = cep;
            this.pais = pais;
        }

        
        public override string ToString(){
            if (complemento != null){
                return ($"{logradouro}, nº {numero}, {complemento}, {cidade}, {estado}, {cep}, {pais}.");
            }
            else
            {
                return ($"{logradouro}, nº {numero}, {cidade}, {estado}, {cep}, {pais}.");
            }
        }
       
    }

    


}
