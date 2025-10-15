using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNotificacao
{
    internal class NotificacaoEmail : Notificacao
    {

        public override void Enviar(string mensagem) {
        
            base.Enviar(mensagem);
            Console.WriteLine("NotificacaoEmail enviado!");
        }
    }
}
