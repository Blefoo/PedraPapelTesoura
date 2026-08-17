Random random = new Random();
string player = "";
string bot = "";
int vitorias = 0;
int derrotas = 0;
int empates = 0;
bool jogarDeNovo = true;
string resposta;

while(jogarDeNovo)
{
    
    while(player != "pedra" && player != "papel" && player != "tesoura")
    {
        Console.WriteLine("Escolha pedra, papel ou tesoura:");
        player = Console.ReadLine().ToLower();
    } 

    switch(random.Next(1, 4))
    {
        case 1:
            bot = "pedra";
            break;
        case 2:
            bot = "papel";
            break;
        case 3:
            bot = "tesoura";
            break;
    }

    if(player == bot)
    {
        Console.WriteLine("Empate!");
        empates++;
    }
    else if (player == "pedra" && bot == "papel" || player == "papel" && bot == "tesoura" || player == "tesoura" && bot == "pedra") {
        Console.WriteLine("Você perdeu!");
        derrotas++;
    }
    else
    {
        Console.WriteLine("Você ganhou!");
        vitorias++;
    }

    Console.WriteLine("Vitórias totais: " + vitorias);
    Console.WriteLine("Empates totais: " + empates);
    Console.WriteLine("Derrotas totais: " + derrotas);

    Console.WriteLine("Deseja jogar novamente? (S/N)");

    resposta = Console.ReadLine().ToUpper();
    if (resposta == "N")
    {
        jogarDeNovo = false;

    }
    else
    {
        player = "";
    }
}