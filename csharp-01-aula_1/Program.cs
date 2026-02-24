Console.WriteLine("=================================");
Console.WriteLine("   Escolha a Linguagem:");
Console.WriteLine("   1 - Java");
Console.WriteLine("   2 - JavaScript");
Console.WriteLine("   3 - C#");
Console.WriteLine("=================================");

if (!int.TryParse(Console.ReadLine(), out int materiaEscolhida))
{
    Console.WriteLine("Opção inválida!");
    return;
}

string nomeMateria = "";

switch (materiaEscolhida)
{
    case 1:
        nomeMateria = "Java";
        break;
    case 2:
        nomeMateria = "JavaScript";
        break;
    case 3:
        nomeMateria = "C#";
        break;
    default:
        Console.WriteLine("Opção inválida!");
        return;
}

Console.WriteLine($"\nVocê escolheu a matéria: {nomeMateria}");

Console.WriteLine("\nQual é sua nota?");
if (!int.TryParse(Console.ReadLine(), out int notaMedia))
{
    Console.WriteLine("Nota inválida!");
    return;
}

if (notaMedia <= 5)
{
    Console.WriteLine($"\nSua nota é {notaMedia}. Não será suficiente para aprovação.");
}
else
{
    Console.WriteLine($"\nSua nota é {notaMedia}. Será suficiente para aprovação.");
}