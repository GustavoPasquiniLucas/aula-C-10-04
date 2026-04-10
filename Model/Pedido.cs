
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Model
{
    public class Pedido
    {
        public int Id { get; set; }
        public IPagavel FormaDePagamento { get; set; }

        public Pedido (int id, IPagavel formaDepagamento)
        {
            Id = id;
            FormaDePagamento = formaDepagamento;
        }

        public List<string> FinalizarPedido()
        {
            List<string> mensagens = new List<string>();

            mensagens.Add($"Finalizando pedido #{Id}");
            mensagens.Add(FormaDePagamento.ProcessarPagamento());
            mensagens.Add(FormaDePagamento.EmitirRecibo());
            return mensagens;
        }
    }
}
