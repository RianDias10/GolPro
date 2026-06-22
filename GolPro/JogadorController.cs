using System;
using System.Collections.Generic;
using System.Linq;

namespace GolPro
{
    // controller do módulo Jogador: concentra a lógica de negócio do cadastro de jogadores,
    // incluindo a regra de que todo jogador deve estar vinculado a um time já cadastrado.
    // a interação visual fica inteiramente na JogadorView (item Bônus: camada View)
    internal class JogadorController : BaseCRUD<JogadorModel, string>
    {
        private JogadorView _view;
        private TimeController _timeController;

        // referência usada apenas para a regra de integridade referencial na exclusão
        // (não pode excluir um jogador que já tenha gols registrados em alguma partida).
        // definida depois da construção, pois PartidaController também depende deste controller
        private PartidaController _partidaController;

        public TimeController TimeController { get { return this._timeController; } }


        public JogadorController(int col, int row, Tela tela, TimeController timeController)
            : base(tela, "jogadores.txt")
        {
            this._view = new JogadorView(col, row);
            this._timeController = timeController;
        }


        public void DefinirDependencias(PartidaController partidaController)
        {
            this._partidaController = partidaController;
        }


        // retorna o jogador correspondente à matrícula informada, ou null se não encontrado.
        // usado por PartidaController para validar e exibir os autores dos gols
        public JogadorModel FindByMatricula(string matricula)
        {
            return this.FindByKey(matricula);
        }


        protected override string GetKey(JogadorModel registro)
        {
            return registro.Matricula;
        }

        protected override List<JogadorModel> CriarRegistrosPadrao()
        {
            // jogadores pré-carregados, vinculados aos dois times padrão criados em
            // TimeController. J001 já nasce com 1 gol, em sintonia com a partida padrão
            // criada em PartidaController (mantém a base de dados de demonstração coerente)
            return new List<JogadorModel>
            {
                new JogadorModel("J001", "João Pereira", "Atacante", "T001", 1),
                new JogadorModel("J002", "Carlos Souza", "Goleiro", "T002", 0)
            };
        }

        protected override void ShowForm()
        {
            this._view.ShowForm();
        }

        protected override string EnterPrimaryKey()
        {
            return this._view.EnterPrimaryKey();
        }

        protected override JogadorModel EnterData(string matricula)
        {
            return this._view.EnterData(matricula, codigo =>
            {
                TimeModel time = this._timeController.FindByKey(codigo);
                return time != null ? time.Nome : null;
            });
        }

        protected override void UpdateData(JogadorModel destino, JogadorModel origem)
        {
            destino.Nome = origem.Nome;
            destino.Posicao = origem.Posicao;
            destino.TimeCodigo = origem.TimeCodigo;
        }

        protected override void ShowData(JogadorModel registro)
        {
            TimeModel time = this._timeController.FindByKey(registro.TimeCodigo);
            this._view.ShowData(registro, time != null ? time.Nome : null);
        }

        protected override int LinhaPrompt() { return this._view.LinhaPrompt; }
        protected override int ColIniPrompt() { return this._view.ColIniPrompt; }
        protected override int ColFimPrompt() { return this._view.ColFimPrompt; }


        // regra de negócio: o time vinculado ao jogador precisa existir no cadastro de times
        protected override bool ValidarRegistro(JogadorModel registro, out string mensagemErro)
        {
            if (this._timeController.FindByKey(registro.TimeCodigo) == null)
            {
                mensagemErro = "Código de time não encontrado no cadastro de times.";
                return false;
            }

            mensagemErro = null;
            return true;
        }


        // regra de negócio: não é possível excluir um jogador que já marcou gols em alguma partida,
        // para preservar a consistência do relatório de artilheiros e do histórico de partidas
        protected override bool PermiteExcluir(JogadorModel registro, out string mensagemErro)
        {
            bool marcouGol = this._partidaController.Registros.Any(p =>
                p.GolsCasa.Contains(registro.Matricula) || p.GolsVisitante.Contains(registro.Matricula));

            if (marcouGol)
            {
                mensagemErro = "Não é possível excluir: jogador possui gols registrados em partidas.";
                return false;
            }

            mensagemErro = null;
            return true;
        }


        protected override string Serialize(JogadorModel registro)
        {
            return string.Join("|", registro.Matricula, registro.Nome, registro.Posicao,
                registro.TimeCodigo, registro.Gols.ToString());
        }

        protected override JogadorModel Deserialize(string linha)
        {
            string[] partes = linha.Split('|');
            return new JogadorModel(partes[0], partes[1], partes[2], partes[3], int.Parse(partes[4]));
        }

    }
}
