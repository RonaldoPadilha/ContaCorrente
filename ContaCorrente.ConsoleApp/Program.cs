using ContaCorrente.ConsoleApp.Entidades;

Conta contaRonaldo = new Conta();
contaRonaldo.id = 1;
contaRonaldo.titular = "Ronaldo";
contaRonaldo.saldo = 3000;
contaRonaldo.limiteDebito = 2000;

Conta contaElissama = new Conta();
contaElissama.id = 2;
contaElissama.titular = "Elissama";
contaElissama.saldo = 7000;
contaElissama.limiteDebito = 5000;


while (true)
{
    Console.Clear();          //      indicador de input
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine($"Conta Corrente");
    Console.WriteLine("---------------------------------------------");
    Console.WriteLine("1 - Saque");
    Console.WriteLine("2 - Depósito");
    Console.WriteLine("3 - Transferência");
    Console.WriteLine("4 - Consulta de Saldo");
    Console.WriteLine("S - Sair");
    Console.WriteLine("---------------------------------------------");
    Console.Write("> ");
    string? opcaoMenu = Console.ReadLine();

    if (opcaoMenu?.ToUpper() == "S")
        break;

    if (opcaoMenu == "1")
    {
        Console.Write("Digite o valor do saque: R$ ");
        decimal valorSaque = Convert.ToDecimal(Console.ReadLine());

        contaRonaldo.sacar(valorSaque);
    }
    else if (opcaoMenu == "2")
    {
        Console.Write("Digite o valor do depósito: R$ ");
        decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

        contaRonaldo.depositar(valorDeposito);
    }
    else if (opcaoMenu == "3")
    {
        Console.Write("Digite o valor da transferência: R$ ");
        decimal valorTransferencia = Convert.ToDecimal(Console.ReadLine());

        contaRonaldo.Transferir(valorTransferencia, contaElissama);

    }
    else if (opcaoMenu == "4")
    {
        contaRonaldo.visualizarSaldo();
    }
}