string fraseDigitada, fraseMemeToNervoso;
Console.Write("Usuário, o que você pensa sobre o Bolsonaro? ");
fraseDigitada = Console.ReadLine()!;

fraseMemeToNervoso =
    $"{fraseDigitada.Remove(10)}... NÃO, PERA.\nTô nervoso";

Console.WriteLine(fraseMemeToNervoso);