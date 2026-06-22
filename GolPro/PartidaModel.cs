using System;
using System.Collections.Generic;

namespace GolPro
{
    // representa uma partida entre dois times, com placar final e os autores de cada gol.
    // a quantidade de matrículas em GolsCasa/GolsVisitante é sempre igual ao respectivo placar
    // (regra garantida estruturalmente em PartidaView.EnterData)
    internal class PartidaModel
    {
        //
        // atributos
        //
        private int _numero;
        private string _timeCasaCodigo;
        private string _timeVisitanteCodigo;
        private DateTime _data;
        private int _placarCasa;
        private int _placarVisitante;
        private List<string> _golsCasa;
        private List<string> _golsVisitante;

        //
        // propriedades
        //
        public int Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }
        public string TimeCasaCodigo
        {
            get { return _timeCasaCodigo; }
            set { _timeCasaCodigo = value; }
        }
        public string TimeVisitanteCodigo
        {
            get { return _timeVisitanteCodigo; }
            set { _timeVisitanteCodigo = value; }
        }
        public DateTime Data
        {
            get { return _data; }
            set { _data = value; }
        }
        public int PlacarCasa
        {
            get { return _placarCasa; }
            set { _placarCasa = value; }
        }
        public int PlacarVisitante
        {
            get { return _placarVisitante; }
            set { _placarVisitante = value; }
        }
        // matrícula do(s) jogador(es) do time da casa que marcaram gol (uma entrada por gol)
        public List<string> GolsCasa
        {
            get { return _golsCasa; }
            set { _golsCasa = value; }
        }
        // matrícula do(s) jogador(es) do time visitante que marcaram gol (uma entrada por gol)
        public List<string> GolsVisitante
        {
            get { return _golsVisitante; }
            set { _golsVisitante = value; }
        }




        //
        // métodos
        //
        public PartidaModel(int numero, string timeCasaCodigo, string timeVisitanteCodigo, DateTime data,
            int placarCasa, int placarVisitante, List<string> golsCasa, List<string> golsVisitante)
        {
            this._numero = numero;
            this._timeCasaCodigo = timeCasaCodigo;
            this._timeVisitanteCodigo = timeVisitanteCodigo;
            this._data = data;
            this._placarCasa = placarCasa;
            this._placarVisitante = placarVisitante;
            this._golsCasa = golsCasa ?? new List<string>();
            this._golsVisitante = golsVisitante ?? new List<string>();
        }


        public PartidaModel()
        {
            this._numero = 0;
            this._timeCasaCodigo = "";
            this._timeVisitanteCodigo = "";
            this._data = DateTime.Today;
            this._placarCasa = 0;
            this._placarVisitante = 0;
            this._golsCasa = new List<string>();
            this._golsVisitante = new List<string>();
        }

    }
}
