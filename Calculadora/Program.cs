while (true)
{
    Console.WriteLine("\n---- Calculadora ----");
    Console.WriteLine("Operações: soma(+), subtração(-), multiplicação(*), divisão(/) ou 'sair'");
    Console.Write("Operação: ");
    string? operacao = Console.ReadLine()?.Trim().ToLower();

    if (operacao == "sair")
    {
        break;
    }

    if (operacao is not ("+" or "+" or "-" or "-" or "*" or "/"))
    {
        Console.WriteLine("Operação inválida");
        continue;
    }

    double a = LerNumero("Primeiro valor: ");
    double b = LerNumero("Segundo valor: ");

    try
    {
        double resultado = Calcular(a, b, operacao);
        Console.WriteLine($"Resultado: {a} {operacao} {b} = {resultado}");
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Erro: não dá para dividir por zero.");
    }
}

static double Calcular(double a, double b, string operacao) => operacao switch
{
    "soma" or "+" => a + b,
    "subtração" or "-" => a - b,
    "multiplicação" or "*" => a * b,
    "divisão" or "/" => b == 0 ? throw new DivideByZeroException() : a / b,
    _ => throw new ArgumentException("Operação desconhecida")
};

static double LerNumero(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        if (double.TryParse(Console.ReadLine(), out double valor))
            return valor;

        Console.WriteLine("Digite um número válido.");
    }
}