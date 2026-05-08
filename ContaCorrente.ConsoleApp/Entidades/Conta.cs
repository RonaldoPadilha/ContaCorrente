namespace ContaCorrente.ConsoleApp.Entidades;

public class Conta
{
    public int id;
    public string? titular;
    public decimal saldo;
    public decimal limiteDebito;
    //
    public void sacar(decimal valorSaque)
    {
        decimal limiteSaque = saldo + limiteDebito;
        if (valorSaque > limiteSaque)
        {
            Console.WriteLine("Não foi possivel fazer o saque. O limite foi ultrapassado!");
            Console.ReadLine();
            return;
        }

        saldo -= valorSaque;//      saldo = saldo - valorSaque

        Console.WriteLine($"O saque de R$ {valorSaque} foi efetuado com sucesso.");
        Console.ReadLine();
    }
    //
    public void depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;//      saldo = saldo + valorDeposite

        Console.WriteLine($"O depósito de R$ {valorDeposito} foi efetuado com sucesso.");
        Console.ReadLine();
    }
    //
    public void Transferir(decimal valorTransferencia, Conta contaDestino)
    {
        decimal limiteSaque = saldo + limiteDebito;

        if (valorTransferencia > limiteSaque)
        {
            Console.WriteLine("Não foi possivel fazer o saque. O limite foi ultrapassado!");
            Console.ReadLine();
            return;
        }

        this.sacar(valorTransferencia);
        contaDestino.depositar(valorTransferencia);
    }
    //
    public void visualizarSaldo()
    {
        Console.WriteLine($"O sanldo da conta de {titular} é de: R$ {saldo}");
        Console.ReadLine();
    }
}
