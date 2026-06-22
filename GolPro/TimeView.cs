using System;
using System.Collections.Generic;

namespace GolPro
{
    // camada de View do módulo Time: herda de Tela as funcionalidades gerais
    // (MontarMoldura, LimparArea, Centralizar, Perguntar) e encapsula toda a
    // lógica de tela específica do cadastro de times (item Bônus: camada View)
    internal class TimeView : Tela
    {
        //
        // atributos
        //
        private int _column, _row, _width, _heigth;
        private List<string> _fields;

        //
        // propriedades usadas pelo TimeController para posicionar a pergunta final do CRUD
        //
        public int LinhaPrompt { get { return this._row + this._heigth - 1; } }
        public int ColIniPrompt { get { return this._column + 1; } }
        public int ColFimPrompt { get { return this._column + this._width - 1; } }




        //
        // métodos
        //
        public TimeView(int col, int row)
        {
            this._column = col;
            this._row = row;

            this._fields = new List<string>();
            this._fields.Add("Código : ");
            this._fields.Add("Nome   : ");
            this._fields.Add("Cidade : ");

            this._width = this._fields[0].Length + 2 + 30;
            this._heigth = this._fields.Count + 2 + 1;
        }


        // desenha a moldura e os rótulos do formulário de Time
        public void ShowForm()
        {
            this.MontarMoldura(this._column, this._row,
                this._column + this._width, this._row + this._heigth);

            int row = this._row + 1;
            this.Centralizar(this._column, this._column + this._width, row, "Cadastro de Times");

            row++;
            for (int i = 0; i < this._fields.Count; i++)
            {
                Console.SetCursorPosition(this._column + 1, row);
                Console.Write(this._fields[i]);
                row++;
            }
        }


        // lê o código informado (chave primária)
        public string EnterPrimaryKey()
        {
            int col = this._column + 1 + this._fields[0].Length;
            int row = this._row + 2;
            Console.SetCursorPosition(col, row);
            return Console.ReadLine() ?? "";
        }


        // lê nome e cidade do time, retornando um TimeModel completo com a chave já conhecida
        public TimeModel EnterData(string codigo)
        {
            int col = this._column + 1 + this._fields[0].Length;
            int row = this._row + 3;

            this.LimparArea(col, row, this._column + this._width - 2, row + this._heigth - 5);

            Console.SetCursorPosition(col, row);
            string nome = Console.ReadLine() ?? "";

            row++;
            Console.SetCursorPosition(col, row);
            string cidade = Console.ReadLine() ?? "";

            return new TimeModel(codigo, nome, cidade);
        }


        // exibe os dados de um time já encontrado
        public void ShowData(TimeModel time)
        {
            int col = this._column + 1 + this._fields[0].Length;
            int row = this._row + 3;

            Console.SetCursorPosition(col, row);
            Console.Write(time.Nome);

            row++;
            Console.SetCursorPosition(col, row);
            Console.Write(time.Cidade);
        }

    }
}
