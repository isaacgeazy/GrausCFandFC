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
    Console.Clear();

    string texto;

    Console.WriteLine("-- Celsius p/ Fahrenheit");
    Console.WriteLine();
    Console.Write("Celsius..: ");
    texto = Console.ReadLine();
    double c = Convert.ToDouble(texto);
    double farehnheit = c * 1.8 + 32;
    Console.WriteLine();
    Console.WriteLine("Resultado: " + Math.Round(farehnheit, 1) + "°F");

    if (farehnheit <= 68)
    {
        Console.WriteLine("Tempo está esfriando/pode estar muito frio");
    }
    else if (farehnheit > 68 && farehnheit <= 82)
    {
        Console.WriteLine("Temperatura agradável");
    }
    else if (farehnheit > 86 && farehnheit <= 95)
    {
        Console.WriteLine("Tempo quente!");
    }
    else if (farehnheit > 95)
    {
        Console.Write("Tempo muito quente!");
    }
}

static void FarToCelsius()
{
    Console.Clear();

    string texto;

    Console.WriteLine("-- Fahrenheit p/ Celsius --");
    Console.WriteLine();
    Console.Write("Fahrenheit..: ");
    texto = Console.ReadLine();
    double f = Convert.ToDouble(texto);
    double celsius = (f - 32) / 1.8;
    Console.WriteLine();
    Console.WriteLine("Resultado: " + Math.Round(celsius, 1) + "°C");
    if (celsius <= 20)
    {
        Console.WriteLine("Tempo está esfriando/pode estar muito frio");
    }
    else if (celsius > 20 && celsius <= 25)
    {
        Console.WriteLine("Temperatura agradável");
    }
    else if (celsius > 25 && celsius <= 30)
    {
        Console.WriteLine("Tempo quente!");
    }
    else if (celsius > 30)
    {
        Console.Write("Tempo muito quente!");
    }


}