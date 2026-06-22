using System;
using System.Collections.Generic;

namespace GolPro
{
    // camada de View do módulo Partida: herda de Tela e encapsula toda a lógica de tela
    // do registro de partidas, incluindo a entrada robusta de data/placar (com retentativa,
    // reaproveitando PerguntarData/PerguntarInteiro herdados de Tela) e a coleta dos
    // jogadores que marcaram cada gol (item Bônus: camada View)
    internal class PartidaView : Tela
    {
        //
        // atributos
        //
        private int _column, _row, _width, _heigth;
        private List<string> _fields;

        //
        // propriedades usadas pelo PartidaController para posicionar a pergunta final do CRUD
        //
        public int LinhaPrompt { get { return this._row + this._heigth - 1; } }
        public int ColIniPrompt { get { return this._column + 1; } }
        public int ColFimPrompt { get { return this._column + this._width - 1; } }




        //
        // métodos
        //
        public PartidaView(int col, int row)
        {
            this._column = col;
            this._row = row;

            this._fields = new List<string>();
            this._fields.Add("Número".PadRight(17) + ": ");
            this._fields.Add("Time da Casa".PadRight(17) + ": ");
            this._fields.Add("Time Visitante".PadRight(17) + ": ");
            this._fields.Add("Data".PadRight(17) + ": ");
            this._fields.Add("Placar Casa".PadRight(17) + ": ");
            this._fields.Add("Placar Visitante".PadRight(17) + ": ");

            this._width = this._fields[0].Length + 2 + 45;
            this._heigth = this._fields.Count + 2 + 1;
        }


        // desenha a moldura e os rótulos do formulário de Partida
        public void ShowForm()
        {
            this.MontarMoldura(this._column, this._row,
                this._column + this._width, this._row + this._heigth);

            int row = this._row + 1;
            this.Centralizar(this._column, this._column + this._width, row, "Registro de Partidas");

            row++;
            for (int i = 0; i < this._fields.Count; i++)
            {
                Console.SetCursorPosition(this._column + 1, row);
                Console.Write(this._fields[i]);
                row++;
            }
        }


        // lê o número informado (chave primária), com retentativa caso não seja um inteiro válido
        public int EnterPrimaryKey()
        {
            int col = this._column + 1 + this._fields[0].Length;
            int row = this._row + 2;

            Console.SetCursorPosition(col, row);
            string resp = Console.ReadLine() ?? "";

            int numero;
            if (!int.TryParse(resp, out numero))
                numero = this.PerguntarInteiro("Número inválido. Digite o número da partida: ",
                    this.LinhaPrompt, this.ColIniPrompt, this.ColFimPrompt);

            this.LimparArea(col, row, col + 9, row);
            Console.SetCursorPosition(col, row);
            Console.Write(numero);

            return numero;
        }


        // lê todos os dados da partida (times, data, placar e os autores de cada gol).
        // buscarTime e buscarJogador são fornecidos pelo Controller para exibir os nomes
        // encontrados, sem que a View dependa diretamente de TimeController/JogadorController
        public PartidaModel EnterData(int numero, Func<string, TimeModel> buscarTime,
            Func<string, JogadorModel> buscarJogador)
        {
            int col = this._column + 1 + this._fields[0].Length;
            int row = this._row + 3;
            int colNome = col + 12;

            this.LimparArea(col, row, this._column + this._width - 2, row + 3);

            // time da casa
            Console.SetCursorPosition(col, row);
            string timeCasaCodigo = Console.ReadLine() ?? "";
            TimeModel timeCasa = buscarTime(timeCasaCodigo);
            Console.SetCursorPosition(colNome, row);
            Console.Write(timeCasa != null ? "(" + timeCasa.Nome + ")" : "(time não encontrado)");

            // time visitante
            row++;
            Console.SetCursorPosition(col, row);
            string timeVisitanteCodigo = Console.ReadLine() ?? "";
            TimeModel timeVisitante = buscarTime(timeVisitanteCodigo);
            Console.SetCursorPosition(colNome, row);
            Console.Write(timeVisitante != null ? "(" + timeVisitante.Nome + ")" : "(time não encontrado)");

            // data da partida (com retentativa, reaproveitando Tela.PerguntarData)
            row++;
            DateTime data = this.PerguntarData("Data da partida (dd/mm/aaaa): ",
                this.LinhaPrompt, this.ColIniPrompt, this.ColFimPrompt);
            Console.SetCursorPosition(col, row);
            Console.Write(data.ToString("dd/MM/yyyy"));

            // placar do time da casa (com retentativa, reaproveitando Tela.PerguntarInteiro)
            row++;
            int placarCasa = this.PerguntarInteiro("Placar do time da casa: ",
                this.LinhaPrompt, this.ColIniPrompt, this.ColFimPrompt);
            Console.SetCursorPosition(col, row);
            Console.Write(placarCasa);

            // placar do time visitante
            row++;
            int placarVisitante = this.PerguntarInteiro("Placar do time visitante: ",
                this.LinhaPrompt, this.ColIniPrompt, this.ColFimPrompt);
            Console.SetCursorPosition(col, row);
            Console.Write(placarVisitante);

            // autores dos gols: a quantidade de matrículas coletadas é sempre igual ao
            // placar informado, garantindo estruturalmente a regra "gols == placar"
            List<string> golsCasa = this.LerGoleadores(placarCasa, "casa", buscarJogador);
            List<string> golsVisitante = this.LerGoleadores(placarVisitante, "visitante", buscarJogador);

            return new PartidaModel(numero, timeCasaCodigo, timeVisitanteCodigo, data,
                placarCasa, placarVisitante, golsCasa, golsVisitante);
        }


        // pergunta, um a um, a matrícula do jogador autor de cada gol marcado por um dos times
        private List<string> LerGoleadores(int quantidadeGols, string timeLabel, Func<string, JogadorModel> buscarJogador)
        {
            List<string> matriculas = new List<string>();

            for (int i = 1; i <= quantidadeGols; i++)
            {
                string pergunta = string.Format("Gol nº {0} do time da {1} - matrícula do jogador: ", i, timeLabel);
                string matricula = this.Perguntar(pergunta, this.LinhaPrompt, this.ColIniPrompt, this.ColFimPrompt);

                JogadorModel jogador = buscarJogador(matricula);
                this.Centralizar(this.ColIniPrompt, this.ColFimPrompt, this.LinhaPrompt - 1,
                    jogador != null ? "(" + jogador.Nome + ")" : "(jogador não encontrado)");

                matriculas.Add(matricula);
            }

            this.LimparArea(this.ColIniPrompt, this.LinhaPrompt - 1, this.ColFimPrompt, this.LinhaPrompt - 1);
            return matriculas;
        }


        // exibe os dados de uma partida já encontrada
        public void ShowData(PartidaModel partida, string nomeCasa, string nomeVisitante)
        {
            int col = this._column + 1 + this._fields[0].Length;
            int colNome = col + 12;
            int row = this._row + 3;

            Console.SetCursorPosition(col, row);
            Console.Write(partida.TimeCasaCodigo);
            Console.SetCursorPosition(colNome, row);
            Console.Write(nomeCasa != null ? "(" + nomeCasa + ")" : "(time não encontrado)");

            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(partida.TimeVisitanteCodigo);
            Console.SetCursorPosition(colNome, row);
            Console.Write(nomeVisitante != null ? "(" + nomeVisitante + ")" : "(time não encontrado)");

            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(partida.Data.ToString("dd/MM/yyyy"));

            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(partida.PlacarCasa);

            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(partida.PlacarVisitante);
        }

    }
}
