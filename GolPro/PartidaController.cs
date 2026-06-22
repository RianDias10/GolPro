using System;
using System.Collections.Generic;
using System.Linq;

namespace GolPro
{
    // controller do módulo Partida: concentra a lógica de negócio do registro de partidas
    // (times devem existir e ser diferentes), a atualização automática do contador de gols
    // de cada jogador, e os dois relatórios que cruzam dados das três entidades:
    // classificação do campeonato e artilheiros. a interação visual fica na PartidaView
    // (item Bônus: camada View); o CRUD reaproveita o template definido em BaseCRUD
    internal class PartidaController : BaseCRUD<PartidaModel, int>
    {
        private PartidaView _view;
        private TimeController _timeController;
        private JogadorController _jogadorController;

        // layout dos relatórios (mesmo padrão de constantes do projeto Biblioteca)
        private const int RPT_COL = 1;
        private const int RPT_ROW = 4;
        private const int RPT_CF = 78;
        private const int RPT_LF = 22;
        private const int RPT_ROW_TITLE = RPT_ROW + 1;
        private const int RPT_ROW_HEADER = RPT_ROW + 2;
        private const int RPT_ROW_DATA = RPT_ROW + 3;
        private const int RPT_ROW_LAST = RPT_LF - 1;
        private const int RPT_ROW_PROMPT = RPT_LF + 1;


        public PartidaController(int col, int row, Tela tela,
            TimeController timeController, JogadorController jogadorController)
            : base(tela, "partidas.txt")
        {
            this._view = new PartidaView(col, row);
            this._timeController = timeController;
            this._jogadorController = jogadorController;
        }


        protected override int GetKey(PartidaModel registro)
        {
            return registro.Numero;
        }

        protected override List<PartidaModel> CriarRegistrosPadrao()
        {
            return new List<PartidaModel>
            {
                new PartidaModel(1, "T001", "T002", DateTime.Today, 1, 0,
                    new List<string> { "J001" }, new List<string>())
            };
        }

        protected override void ShowForm()
        {
            this._view.ShowForm();
        }

        protected override int EnterPrimaryKey()
        {
            return this._view.EnterPrimaryKey();
        }

        protected override PartidaModel EnterData(int numero)
        {
            return this._view.EnterData(numero,
                codigo => this._timeController.FindByKey(codigo),
                matricula => this._jogadorController.FindByMatricula(matricula));
        }

        protected override void UpdateData(PartidaModel destino, PartidaModel origem)
        {
            destino.TimeCasaCodigo = origem.TimeCasaCodigo;
            destino.TimeVisitanteCodigo = origem.TimeVisitanteCodigo;
            destino.Data = origem.Data;
            destino.PlacarCasa = origem.PlacarCasa;
            destino.PlacarVisitante = origem.PlacarVisitante;
            destino.GolsCasa = origem.GolsCasa;
            destino.GolsVisitante = origem.GolsVisitante;
        }

        protected override void ShowData(PartidaModel registro)
        {
            TimeModel casa = this._timeController.FindByKey(registro.TimeCasaCodigo);
            TimeModel visitante = this._timeController.FindByKey(registro.TimeVisitanteCodigo);
            this._view.ShowData(registro, casa != null ? casa.Nome : null, visitante != null ? visitante.Nome : null);
        }

        protected override int LinhaPrompt() { return this._view.LinhaPrompt; }
        protected override int ColIniPrompt() { return this._view.ColIniPrompt; }
        protected override int ColFimPrompt() { return this._view.ColFimPrompt; }


        // regra de negócio: a partida só pode ser registrada entre dois times diferentes,
        // ambos já cadastrados no sistema
        protected override bool ValidarRegistro(PartidaModel registro, out string mensagemErro)
        {
            if (registro.TimeCasaCodigo == registro.TimeVisitanteCodigo)
            {
                mensagemErro = "Os times da partida devem ser diferentes.";
                return false;
            }

            if (this._timeController.FindByKey(registro.TimeCasaCodigo) == null)
            {
                mensagemErro = "Time da casa não encontrado no cadastro de times.";
                return false;
            }

            if (this._timeController.FindByKey(registro.TimeVisitanteCodigo) == null)
            {
                mensagemErro = "Time visitante não encontrado no cadastro de times.";
                return false;
            }

            mensagemErro = null;
            return true;
        }


        // regra de negócio: ao incluir uma partida, o contador de gols de cada jogador
        // que marcou gol é incrementado automaticamente
        protected override void AoIncluir(PartidaModel novo)
        {
            this.AjustarGols(novo.GolsCasa, 1);
            this.AjustarGols(novo.GolsVisitante, 1);
        }

        // ao alterar uma partida, primeiro desfaz os gols antigos e depois aplica os novos,
        // mantendo o contador de cada jogador sempre consistente com as partidas registradas
        protected override void AoAlterar(PartidaModel registroAtual, PartidaModel novosDados)
        {
            this.AjustarGols(registroAtual.GolsCasa, -1);
            this.AjustarGols(registroAtual.GolsVisitante, -1);
            this.AjustarGols(novosDados.GolsCasa, 1);
            this.AjustarGols(novosDados.GolsVisitante, 1);
        }

        // ao excluir uma partida, desfaz os gols que haviam sido contabilizados por ela
        protected override void AoExcluir(PartidaModel removido)
        {
            this.AjustarGols(removido.GolsCasa, -1);
            this.AjustarGols(removido.GolsVisitante, -1);
        }

        private void AjustarGols(List<string> matriculas, int delta)
        {
            foreach (string matricula in matriculas)
            {
                JogadorModel jogador = this._jogadorController.FindByMatricula(matricula);
                if (jogador != null)
                    jogador.Gols = Math.Max(0, jogador.Gols + delta);
            }
        }


        protected override string Serialize(PartidaModel registro)
        {
            return string.Join("|",
                registro.Numero.ToString(),
                registro.TimeCasaCodigo,
                registro.TimeVisitanteCodigo,
                registro.Data.ToString("yyyy-MM-dd"),
                registro.PlacarCasa.ToString(),
                registro.PlacarVisitante.ToString(),
                string.Join(",", registro.GolsCasa),
                string.Join(",", registro.GolsVisitante));
        }

        protected override PartidaModel Deserialize(string linha)
        {
            string[] partes = linha.Split('|');
            List<string> golsCasa = partes[6].Length > 0 ? partes[6].Split(',').ToList() : new List<string>();
            List<string> golsVisitante = partes[7].Length > 0 ? partes[7].Split(',').ToList() : new List<string>();

            return new PartidaModel(
                int.Parse(partes[0]), partes[1], partes[2], DateTime.Parse(partes[3]),
                int.Parse(partes[4]), int.Parse(partes[5]), golsCasa, golsVisitante);
        }


        // ----------------------------------------------------------------------
        // relatórios: cruzam dados de Time, Jogador e Partida
        // ----------------------------------------------------------------------

        // classe auxiliar (não persistida) usada apenas para acumular as estatísticas
        // de cada time durante o cálculo do relatório de classificação
        private class EstatisticaTime
        {
            public string Codigo;
            public string Nome;
            public int Jogos, Vitorias, Empates, Derrotas, GolsPro, GolsContra;
            public int SaldoGols { get { return this.GolsPro - this.GolsContra; } }
            public int Pontos { get { return this.Vitorias * 3 + this.Empates; } }
        }


        // relatório de classificação do campeonato, ordenado por pontos e saldo de gols
        public void ReportClassificacao()
        {
            const int COL_POS = 3, COL_TIME = 7, COL_J = 34, COL_V = 39, COL_E = 44,
                COL_D = 49, COL_GP = 54, COL_GC = 59, COL_SG = 64, COL_PTS = 70;

            Dictionary<string, EstatisticaTime> estat = new Dictionary<string, EstatisticaTime>();
            foreach (TimeModel time in this._timeController.Registros)
            {
                estat[time.Codigo] = new EstatisticaTime { Codigo = time.Codigo, Nome = time.Nome };
            }

            foreach (PartidaModel partida in this._registros)
            {
                EstatisticaTime casa, visitante;
                if (!estat.TryGetValue(partida.TimeCasaCodigo, out casa)) continue;
                if (!estat.TryGetValue(partida.TimeVisitanteCodigo, out visitante)) continue;

                casa.Jogos++; visitante.Jogos++;
                casa.GolsPro += partida.PlacarCasa; casa.GolsContra += partida.PlacarVisitante;
                visitante.GolsPro += partida.PlacarVisitante; visitante.GolsContra += partida.PlacarCasa;

                if (partida.PlacarCasa > partida.PlacarVisitante) { casa.Vitorias++; visitante.Derrotas++; }
                else if (partida.PlacarCasa < partida.PlacarVisitante) { visitante.Vitorias++; casa.Derrotas++; }
                else { casa.Empates++; visitante.Empates++; }
            }

            List<EstatisticaTime> classificacao = estat.Values
                .OrderByDescending(e => e.Pontos)
                .ThenByDescending(e => e.SaldoGols)
                .ThenByDescending(e => e.GolsPro)
                .ToList();

            this._tela.MontarMoldura(RPT_COL, RPT_ROW, RPT_CF, RPT_LF);
            this._tela.Centralizar(RPT_COL, RPT_CF, RPT_ROW_TITLE, "Classificação do Campeonato");

            Console.SetCursorPosition(COL_POS, RPT_ROW_HEADER); Console.Write("Pos");
            Console.SetCursorPosition(COL_TIME, RPT_ROW_HEADER); Console.Write("Time");
            Console.SetCursorPosition(COL_J, RPT_ROW_HEADER); Console.Write("J");
            Console.SetCursorPosition(COL_V, RPT_ROW_HEADER); Console.Write("V");
            Console.SetCursorPosition(COL_E, RPT_ROW_HEADER); Console.Write("E");
            Console.SetCursorPosition(COL_D, RPT_ROW_HEADER); Console.Write("D");
            Console.SetCursorPosition(COL_GP, RPT_ROW_HEADER); Console.Write("GP");
            Console.SetCursorPosition(COL_GC, RPT_ROW_HEADER); Console.Write("GC");
            Console.SetCursorPosition(COL_SG, RPT_ROW_HEADER); Console.Write("SG");
            Console.SetCursorPosition(COL_PTS, RPT_ROW_HEADER); Console.Write("Pts");

            int row = RPT_ROW_DATA;
            for (int i = 0; i < classificacao.Count; i++)
            {
                if (row > RPT_ROW_LAST) break;
                EstatisticaTime e = classificacao[i];

                Console.SetCursorPosition(COL_POS, row); Console.Write(i + 1);
                Console.SetCursorPosition(COL_TIME, row); Console.Write(this.Truncate(e.Nome, COL_J - COL_TIME - 1));
                Console.SetCursorPosition(COL_J, row); Console.Write(e.Jogos);
                Console.SetCursorPosition(COL_V, row); Console.Write(e.Vitorias);
                Console.SetCursorPosition(COL_E, row); Console.Write(e.Empates);
                Console.SetCursorPosition(COL_D, row); Console.Write(e.Derrotas);
                Console.SetCursorPosition(COL_GP, row); Console.Write(e.GolsPro);
                Console.SetCursorPosition(COL_GC, row); Console.Write(e.GolsContra);
                Console.SetCursorPosition(COL_SG, row); Console.Write(e.SaldoGols);
                Console.SetCursorPosition(COL_PTS, row); Console.Write(e.Pontos);

                row++;
            }

            if (classificacao.Count == 0)
                this._tela.Centralizar(RPT_COL, RPT_CF, row, "Nenhum time cadastrado.");

            this._tela.Perguntar("Tecle Enter para voltar: ", RPT_ROW_PROMPT, RPT_COL + 1, RPT_CF - 1);
        }


        // relatório de artilheiros do campeonato, ordenado pela quantidade de gols marcados
        public void ReportArtilheiros()
        {
            const int COL_POS = 3, COL_NOME = 7, COL_TIME = 35, COL_GOLS = 62;

            List<JogadorModel> artilheiros = this._jogadorController.Registros
                .Where(j => j.Gols > 0)
                .OrderByDescending(j => j.Gols)
                .ToList();

            this._tela.MontarMoldura(RPT_COL, RPT_ROW, RPT_CF, RPT_LF);
            this._tela.Centralizar(RPT_COL, RPT_CF, RPT_ROW_TITLE, "Artilheiros do Campeonato");

            Console.SetCursorPosition(COL_POS, RPT_ROW_HEADER); Console.Write("Pos");
            Console.SetCursorPosition(COL_NOME, RPT_ROW_HEADER); Console.Write("Jogador");
            Console.SetCursorPosition(COL_TIME, RPT_ROW_HEADER); Console.Write("Time");
            Console.SetCursorPosition(COL_GOLS, RPT_ROW_HEADER); Console.Write("Gols");

            int row = RPT_ROW_DATA;
            for (int i = 0; i < artilheiros.Count; i++)
            {
                if (row > RPT_ROW_LAST) break;
                JogadorModel jogador = artilheiros[i];
                TimeModel time = this._timeController.FindByKey(jogador.TimeCodigo);
                string nomeTime = time != null ? time.Nome : "(não encontrado)";

                Console.SetCursorPosition(COL_POS, row); Console.Write(i + 1);
                Console.SetCursorPosition(COL_NOME, row); Console.Write(this.Truncate(jogador.Nome, COL_TIME - COL_NOME - 1));
                Console.SetCursorPosition(COL_TIME, row); Console.Write(this.Truncate(nomeTime, COL_GOLS - COL_TIME - 1));
                Console.SetCursorPosition(COL_GOLS, row); Console.Write(jogador.Gols);

                row++;
            }

            if (artilheiros.Count == 0)
                this._tela.Centralizar(RPT_COL, RPT_CF, row, "Nenhum gol registrado até o momento.");

            this._tela.Perguntar("Tecle Enter para voltar: ", RPT_ROW_PROMPT, RPT_COL + 1, RPT_CF - 1);
        }


        // trunca uma string para não ultrapassar o limite de colunas disponível
        private string Truncate(string text, int maxLength)
        {
            if (text.Length <= maxLength) return text;
            return text.Substring(0, maxLength - 1) + "…";
        }

    }
}
