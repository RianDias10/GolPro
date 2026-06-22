using System;
using System.Collections.Generic;

namespace GolPro
{
    // camada de View do módulo Jogador: herda de Tela e encapsula toda a
    // lógica de tela específica do cadastro de jogadores (item Bônus: camada View).
    // a busca do time vinculado é feita pelo Controller; a View apenas recebe,
    // via delegate, o nome a ser exibido, sem depender diretamente de TimeController
    internal class JogadorView : Tela
    {
        //
        // atributos
        //
        private int _column, _row, _width, _heigth;
        private List<string> _fields;

        //
        // propriedades usadas pelo JogadorController para posicionar a pergunta final do CRUD
        //
        public int LinhaPrompt { get { return this._row + this._heigth - 1; } }
        public int ColIniPrompt { get { return this._column + 1; } }
        public int ColFimPrompt { get { return this._column + this._width - 1; } }




        //
        // métodos
        //
        public JogadorView(int col, int row)
        {
            this._column = col;
            this._row = row;

            this._fields = new List<string>();
            this._fields.Add("Matrícula : ");
            this._fields.Add("Nome      : ");
            this._fields.Add("Posição   : ");
            this._fields.Add("Cód. Time : ");

            this._width = this._fields[0].Length + 2 + 30;
            this._heigth = this._fields.Count + 2 + 1;
        }


        // desenha a moldura e os rótulos do formulário de Jogador
        public void ShowForm()
        {
            this.MontarMoldura(this._column, this._row,
                this._column + this._width, this._row + this._heigth);

            int row = this._row + 1;
            this.Centralizar(this._column, this._column + this._width, row, "Cadastro de Jogadores");

            row++;
            for (int i = 0; i < this._fields.Count; i++)
            {
                Console.SetCursorPosition(this._column + 1, row);
                Console.Write(this._fields[i]);
                row++;
            }
        }


        // lê a matrícula informada (chave primária)
        public string EnterPrimaryKey()
        {
            int col = this._column + 1 + this._fields[0].Length;
            int row = this._row + 2;
            Console.SetCursorPosition(col, row);
            return Console.ReadLine() ?? "";
        }


        // lê nome, posição e código do time vinculado, exibindo o nome do time encontrado
        // (buscarNomeTime é fornecido pelo Controller, que conhece o TimeController)
        public JogadorModel EnterData(string matricula, Func<string, string> buscarNomeTime)
        {
            int col = this._column + 1 + this._fields[0].Length;
            int row = this._row + 3;

            this.LimparArea(col, row, this._column + this._width - 2, row + this._heigth - 4);

            Console.SetCursorPosition(col, row);
            string nome = Console.ReadLine() ?? "";

            row++;
            Console.SetCursorPosition(col, row);
            string posicao = Console.ReadLine() ?? "";

            row++;
            Console.SetCursorPosition(col, row);
            string codigoTime = Console.ReadLine() ?? "";

            // exibe o nome do time encontrado logo abaixo do código informado
            string nomeTime = buscarNomeTime(codigoTime);
            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(nomeTime ?? "(time não encontrado)");

            return new JogadorModel(matricula, nome, posicao, codigoTime);
        }


        // exibe os dados de um jogador já encontrado
        public void ShowData(JogadorModel jogador, string nomeTime)
        {
            int col = this._column + 1 + this._fields[0].Length;
            int row = this._row + 3;

            Console.SetCursorPosition(col, row);
            Console.Write(jogador.Nome);

            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(jogador.Posicao);

            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(jogador.TimeCodigo);

            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(nomeTime ?? "(time não encontrado)");
        }

    }
}
