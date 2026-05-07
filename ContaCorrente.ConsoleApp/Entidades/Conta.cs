namespace ContaCorrente.ConsoleApp.Entidades;

// Centraliza atributos e metodos em comun
public static class Conta
{
    public static int id = 1;
    public static decimal saldo = 1200;
    public static decimal limiteDebito = 800;

    public static void sacar(decimal valorSaque)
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

    public static void depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;//      saldo = saldo + valorDeposite

        Console.WriteLine($"O depósito de R$ {valorDeposito} foi efetuado com sucesso.");
        Console.ReadLine();
    }

    public static void visualizarSaldo()
    {
        Console.WriteLine($"O sanldo da conta é de: R$ {saldo}");
        Console.ReadLine();
    }
}
