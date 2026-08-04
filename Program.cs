/* preciso converter celsius para farehnheit e farenheit para celsius,
 mas dessa vez vou dar opçao para escolher */

Console.Clear();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine(" Conversor de temperatura ");
Console.ResetColor();
Console.WriteLine();

string op;

Console.WriteLine("Celsius para Fahrenheit (opção 1) ou Farenheit para Celsius (opção 2) ");
Console.Write("Digite a sua opção: ");
op = Console.ReadLine();
int opcao = Convert.ToInt16(op);

switch (opcao)
{
    case 1:
        CelsiusToFar();
        break;

    case 2:
        FarToCelsius();
        break;

    default:
        Console.Write("Opção 1 ou 2");
        break;
}

static void CelsiusToFar()
{
    Console.WriteLine("Celsius");
}

static void FarToCelsius()
{
    Console.WriteLine("Fahrenheit");

}