using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNotificacao
{
    internal class NotificacaoPush : Notificacao
    {
        public override void Enviar(string mensagem)
        {

            base.Enviar(mensagem);
            Console.WriteLine("NotificacaoPush enviado!");
        }
    }
}
