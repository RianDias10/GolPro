using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace GolPro
{
    // classe responsável por toda a interação visual no console (moldura, menus, perguntas).
    // reaproveitada a partir do projeto didático "Sistema de Biblioteca", servindo de base
    // para as classes de View específicas de cada entidade (heranca: TimeView/JogadorView/PartidaView : Tela)
    internal class Tela
    {
        //
        // atributos
        //
        private ConsoleColor _corFundo;
        private ConsoleColor _corTexto;




        //
        // métodos
        //

        // método construtor
        // recebe valores iniciais das cores de fundo e texto
        public Tela(ConsoleColor cf, ConsoleColor ct)
        {
            this._corFundo = cf;
            this._corTexto = ct;
        }

        // método construtor sobrecarregado
        public Tela() { }




        // método PrepararTela
        // limpa a tela e prepara para impressão de dados
        public void PrepararTela(string titulo, int ci, int li, int cf, int lf)
        {
            Console.BackgroundColor = this._corFundo;
            Console.ForegroundColor = this._corTexto;
            Console.Clear();
            this.MontarMoldura(ci, li, cf, lf);
            this.Centralizar(ci, cf, li + 1, titulo);
        }

        // método Centralizar
        // centraliza uma mensagem em determinada linha
        public void Centralizar(int ci, int cf, int linha, string texto)
        {
            int coluna = ci + ((cf - ci - texto.Length) / 2);
            Console.SetCursorPosition(coluna, linha);
            Console.Write(texto);
        }


        // método Perguntar
        // faz uma pergunta ao usuário
        public string Perguntar(string pergunta, int linha, int ci, int cf)
        {
            string resp;
            this.LimparArea(ci, linha, cf, linha);
            Console.SetCursorPosition(ci, linha);
            Console.Write(pergunta);
            resp = Console.ReadLine();
            // entrada nula (ex.: Ctrl+Z) é tratada como string vazia, evitando NullReferenceException
            return (resp ?? "").ToLower();
        }


        // método PerguntarInteiro
        // pergunta repetidamente até o usuário informar um número inteiro válido
        public int PerguntarInteiro(string pergunta, int linha, int ci, int cf)
        {
            int valor;
            while (true)
            {
                string resp = this.Perguntar(pergunta, linha, ci, cf);
                if (int.TryParse(resp, out valor))
                    return valor;

                this.LimparArea(ci, linha + 1, cf, linha + 1);
                Console.SetCursorPosition(ci, linha + 1);
                Console.Write("Valor inválido! Digite um número inteiro. Tecle Enter para tentar novamente.");
                Console.ReadLine();
                this.LimparArea(ci, linha + 1, cf, linha + 1);
            }
        }


        // método PerguntarData
        // pergunta repetidamente até o usuário informar uma data válida no formato dd/MM/yyyy
        public DateTime PerguntarData(string pergunta, int linha, int ci, int cf)
        {
            DateTime valor;
            while (true)
            {
                string resp = this.Perguntar(pergunta, linha, ci, cf);
                if (DateTime.TryParse(resp, out valor))
                    return valor;

                this.LimparArea(ci, linha + 1, cf, linha + 1);
                Console.SetCursorPosition(ci, linha + 1);
                Console.Write("Data inválida! Use o formato dd/mm/aaaa. Tecle Enter para tentar novamente.");
                Console.ReadLine();
                this.LimparArea(ci, linha + 1, cf, linha + 1);
            }
        }


        // método LimparArea
        // limpa uma área retangular da tela
        public void LimparArea(int ci, int li, int cf, int lf)
        {
            for (int x = ci; x <= cf; x++)
            {
                for (int y = li; y <= lf; y++)
                {
                    Console.SetCursorPosition(x, y);
                    Console.Write(" ");
                }
            }
        }

        // método MontarMoldura
        // desenha uma moldura retangular na tela
        public void MontarMoldura(int ci, int li, int cf, int lf)
        {
            int linha, coluna;

            // pede para limpar a area antes de desenhar a moldura
            this.LimparArea(ci, li, cf, lf);

            // desenha as bordas horizontais
            for (coluna = ci; coluna <= cf; coluna++)
            {
                Console.SetCursorPosition(coluna, li);
                Console.Write('═');

                Console.SetCursorPosition(coluna, lf);
                Console.Write('═');
            }

            // desenha as bordas verticais
            for (linha = li; linha <= lf; linha++)
            {
                Console.SetCursorPosition(ci, linha);
                Console.Write("║");

                Console.SetCursorPosition(cf, linha);
                Console.Write("║");
            }

            // desenha o canto superior esquerdo
            Console.SetCursorPosition(ci, li);
            Console.Write('╔');

            // desenha o canto superior direito
            Console.SetCursorPosition(cf, li);
            Console.Write('╗');

            // desenha o canto inferior esquerdo
            Console.SetCursorPosition(ci, lf);
            Console.Write('╚');

            // desenha o canto inferior direito
            Console.SetCursorPosition(cf, lf);
            Console.Write('╝');
        }


        public string MostrarMenu(int colini, int linini, List<string> opcoes)
        {
            string op;
            int x;
            int colfin = colini + opcoes[0].Length + 1;
            int linfin = linini + opcoes.Count() + 2;

            this.MontarMoldura(colini, linini, colfin, linfin);
            for (x = 0; x < opcoes.Count(); x++)
            {
                Console.SetCursorPosition(colini + 1, linini + 1 + x);
                Console.Write(opcoes[x]);
            }
            Console.SetCursorPosition(colini + 1, linini + 1 + x);
            Console.Write("Opção : ");
            op = Console.ReadLine();

            return (op ?? "").ToLower();
        }

    }
}
