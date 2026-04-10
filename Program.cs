using ConsoleApp1.Interfaces;
using ConsoleApp1.Model;

Console.Write("Digite o numero do pedidop: ");
int numeroPedido = int.Parse(Console.ReadLine());

Console.Write("Digite o valor do pedido: ");
decimal valor = decimal.Parse(Console.ReadLine());

Console.WriteLine("\nEscolha a forma do pagamento");
Console.WriteLine("1 - Cartao de credito");
Console.WriteLine("2 - Boleto Bancario");
Console.WriteLine("Opção: ");
string opcao = Console.ReadLine();

IPagavel pagamento;
switch (opcao)
{
    case "1":
        Console.WriteLine("Digite o numero do cartao: ");
        string numeroCartao = Console.ReadLine();
        pagamento = new PagamentoCartao(valor, numeroCartao);
    break;

    case "2":
        Console.WriteLine("Digite o codigo de barrras do boleto: ");
        string codigoBarras = Console.ReadLine();
        pagamento = new PagamentoBoleto(valor, codigoBarras);
        break;

    default:
        Console.WriteLine("Opcão Invalida");
        return;
}

Pedido pedido = new Pedido(numeroPedido, pagamento);

foreach (var msg in pedido.FinalizarPedido())
{
    Console.WriteLine(msg);
}