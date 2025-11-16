using System;

namespace PedraPapelTesouraPOO
{
    class Jogador
    {
        public string Escolha;
    }

    class JogadorHumano : Jogador
    {
        public void Escolher()
        {
            Console.WriteLine("\n ======= Bem vindo ao Machine JoKenPo! ======= ");
            Console.WriteLine("Vamos la!!! Ecolha entre: Pedra, Papel ou Tesoura: ");
            Escolha = Console.ReadLine().ToLower();  // perguntar professor para corrigir possivel erros de digitação do usuario
        }
    }

     class Computador : Jogador
    {
        static Random r = new Random(); //o computador stava sempre escolhendo a mesma coisa - com static ele vai resetar

        public void Sortear()
        {
            string[] opcoes = { "pedra", "papel", "tesoura" };
            Escolha = opcoes[r.Next(3)];
        }
    }

    class Jogo
    {
        public void Vitoria() => Console.WriteLine("Você venceu!");
        public void Derrota() => Console.WriteLine("Você perdeu!");

        public void Iniciar()
        {
            JogadorHumano j1 = new JogadorHumano();
            Computador pc = new Computador();

            int vitoriasJogador = 0;
            int vitoriasPc = 0;

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\n======= INICIANDO RODADA NUMERO {i} =======");

                j1.Escolher();
                pc.Sortear();

                Console.WriteLine("O Pc escolheu: " + pc.Escolha);

                if (j1.Escolha == pc.Escolha)
                {
                    Console.WriteLine("Empate!");
                }
                else if ((j1.Escolha == "pedra" && pc.Escolha == "tesoura") ||
                         (j1.Escolha == "papel" && pc.Escolha == "pedra") ||
                         (j1.Escolha == "tesoura" && pc.Escolha == "papel"))
                {
                    Vitoria();
                    vitoriasJogador++;
                }
                else
                {
                    Derrota();
                    vitoriasPc++;
                }
            }
            Console.WriteLine("\n ============ Nesta grandiosa melhor de 3 o resultado foi: ============");
            if (vitoriasJogador > vitoriasPc)
            Console.WriteLine("\n ============ Parabéns! Você Foi o Grande Campeão ============");
            else if (vitoriasJogador < vitoriasPc)
            Console.WriteLine("\n Você perdeu, As habilidades da Maquina foram muito superiores!!!");
            else
            Console.WriteLine("\n Contra todas as espectativas vocês empataram... que batalha emocionante!!!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            new Jogo().Iniciar();
        }
    }
}
