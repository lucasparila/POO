using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContaBancaria
{
    public class ContaBancaria
    {
        private string titular;
        private double saldo;

        public string getTitular()
        {
            return this.titular;
        }

        private void setTitular(string titular)
        {
            this.titular = titular;
        }
        public double getSaldo()
        {
            return this.saldo;
        }

        private void setSaldo(double saldo)
        {
            this.saldo = saldo;
        }

        public void depositar(double valor)
        {
            setSaldo(this.saldo += valor);
        }

        public bool sacar(double valor){
            if(saldo >= valor)
            {
                setSaldo(saldo - valor);
                return true;
            }
            else
            {
                return false;
            }
        }
    
    }
}
