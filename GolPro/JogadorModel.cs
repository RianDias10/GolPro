using System;

namespace GolPro
{
    // representa um jogador vinculado a um time do campeonato
    internal class JogadorModel
    {
        //
        // atributos
        //
        private string _matricula;
        private string _nome;
        private string _posicao;
        private string _timeCodigo;
        private int _gols;

        //
        // propriedades
        //
        public string Matricula
        {
            get { return _matricula; }
            set { _matricula = value; }
        }
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }
        public string Posicao
        {
            get { return _posicao; }
            set { _posicao = value; }
        }
        public string TimeCodigo
        {
            get { return _timeCodigo; }
            set { _timeCodigo = value; }
        }
        // contador de gols marcados pelo jogador no campeonato.
        // atualizado automaticamente pelo PartidaController ao incluir/alterar/excluir uma partida
        public int Gols
        {
            get { return _gols; }
            set { _gols = value; }
        }




        //
        // métodos
        //
        public JogadorModel(string matricula, string nome, string posicao, string timeCodigo)
        {
            this._matricula = matricula;
            this._nome = nome;
            this._posicao = posicao;
            this._timeCodigo = timeCodigo;
            this._gols = 0;
        }

        // construtor sobrecarregado usado ao carregar um jogador já existente do arquivo,
        // onde o total de gols já marcados precisa ser preservado
        public JogadorModel(string matricula, string nome, string posicao, string timeCodigo, int gols)
        {
            this._matricula = matricula;
            this._nome = nome;
            this._posicao = posicao;
            this._timeCodigo = timeCodigo;
            this._gols = gols;
        }


        public JogadorModel()
        {
            this._matricula = "";
            this._nome = "";
            this._posicao = "";
            this._timeCodigo = "";
            this._gols = 0;
        }

    }
}
