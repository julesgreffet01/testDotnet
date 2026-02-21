int nbEtage;

while (true)
{
    Console.Write("Veuillez rentrer le nombre d'étages de votre sapin : ");

    string? input = Console.ReadLine();

    if (int.TryParse(input, out nbEtage) && nbEtage > 0)
        break;

    Console.WriteLine("Veuillez entrer un nombre entier positif.");
    Console.WriteLine("----------------------------------");
}

int largeurMax = 2 * nbEtage - 1;

for (int i = 0; i < nbEtage; i++)
{
    int nbHash = 2 * i + 1;
    int nbSpace = (largeurMax - nbHash) / 2;

    string row = new string(' ', nbSpace) + new string('#', nbHash);
    Console.WriteLine(row);
}

int largeurTronc = Math.Max(1, nbEtage / 3);
int hauteurTronc = Math.Max(1, nbEtage / 3);

int espaceTronc = (largeurMax - largeurTronc) / 2;

for (int i = 0; i < hauteurTronc; i++)
{
    string row = new string(' ', espaceTronc) + new string('+', largeurTronc);
    Console.WriteLine(row);
}