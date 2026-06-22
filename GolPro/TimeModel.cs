using System;

namespace GolPro
{
    // representa um time participante do campeonato
    internal class TimeModel
    {
        //
        // atributos
        //
        private string _codigo;
        private string _nome;
        private string _cidade;

        //
        // propriedades
        //
        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }
        public string Cidade
        {
            get { return _cidade; }
            set { _cidade = value; }
        }




        //
        // métodos
        //
        public TimeModel(string codigo, string nome, string cidade)
        {
            this._codigo = codigo;
            this._nome = nome;
            this._cidade = cidade;
        }


        public TimeModel()
        {
            this._codigo = "";
            this._nome = "";
            this._cidade = "";
        }

    }
}
