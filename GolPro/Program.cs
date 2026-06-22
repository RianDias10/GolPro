using System;
using System.Collections.Generic;

namespace GolPro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tela minhaTela = new Tela(ConsoleColor.Black, ConsoleColor.Green);

            TimeController timeController = new TimeController(10, 5, minhaTela);
            JogadorController jogadorController = new JogadorController(10, 5, minhaTela, timeController);
            PartidaController partidaController = new PartidaController(10, 5, minhaTela,
                timeController, jogadorController);

            // injeção tardia: os controllers precisam se referenciar mutuamente para
            // garantir as regras de integridade referencial na exclusão
            timeController.DefinirDependencias(jogadorController, partidaController);
            jogadorController.DefinirDependencias(partidaController);

            // carrega os dados salvos em execuções anteriores (ou os registros padrão,
            // se for a primeira execução e os arquivos .txt ainda não existirem)
            timeController.CarregarArquivo();
            jogadorController.CarregarArquivo();
            partidaController.CarregarArquivo();

            string opcao = "";
            List<string> opcoesMenu = new List<string>();
            opcoesMenu.Add("1 - Times                 ");
            opcoesMenu.Add("2 - Jogadores             ");
            opcoesMenu.Add("3 - Partidas              ");
            opcoesMenu.Add("4 - Classificação         ");
            opcoesMenu.Add("5 - Artilheiros           ");
            opcoesMenu.Add("0 - Sair                  ");

            while (true)
            {
                minhaTela.PrepararTela("GolPro - Campeonato Esportivo", 0, 0, 79, 24);
                opcao = minhaTela.MostrarMenu(2, 2, opcoesMenu);

                if (opcao == "0")
                {
                    timeController.SalvarArquivo();
                    jogadorController.SalvarArquivo();
                    partidaController.SalvarArquivo();

                    Console.Clear();
                    Console.WriteLine("Dados salvos. Até a próxima partida!");
                    break;
                }

                // qualquer erro inesperado durante um CRUD ou relatório é exibido ao
                // usuário, sem encerrar o programa abruptamente (robustez exigida na Nota 10)
                try
                {
                    if (opcao == "1") timeController.CRUD();
                    else if (opcao == "2") jogadorController.CRUD();
                    else if (opcao == "3") partidaController.CRUD();
                    else if (opcao == "4") partidaController.ReportClassificacao();
                    else if (opcao == "5") partidaController.ReportArtilheiros();
                }
                catch (Exception ex)
                {
                    Console.Clear();
                    Console.WriteLine("Ocorreu um erro inesperado: " + ex.Message);
                    Console.WriteLine("Tecle Enter para voltar ao menu.");
                    Console.ReadLine();
                }
            }
        }
    }
}
