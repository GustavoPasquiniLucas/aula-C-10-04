
namespace ConsoleApp1.Model
{
    public class PagamentoCartao : PagamentoBase
    {
        public string NumeroCartao { get; set; }

        public PagamentoCartao(decimal valor, string numeroCartao)
            : base(valor)
        {
            NumeroCartao = numeroCartao;
        }
        public override string ProcessarPagamento()
        {
            return $"Processo pagamento no cartão em {Data} no valor de {Valor}";
        }
    }
}
