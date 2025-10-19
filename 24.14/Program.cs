using _24._14;


class Program
{
    static void Main(string[] args)
    {


        Persona P = new Insegnante
        {
            Nome = "P",
            Cognome = "R",
            Materia = "ITA"
        };
        Console.WriteLine("inserisci nome");
        Persona S = new studente
        {
            
            Nome = Console.ReadLine(),
            Cognome = "L",
            Classe = "4b"
        };
        StampaNC(P);
        StampaNC(S);

    }
    private static void StampaNC(Persona P)
    {
        Console.WriteLine($"Nome = {P.Nome}");
        Console.WriteLine($"Cognome = {P.Cognome}");
    }
}

