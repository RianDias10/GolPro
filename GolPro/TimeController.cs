using System;
using System.Collections.Generic;
using System.Linq;

namespace GolPro
{
    // controller do módulo Time: concentra a lógica de negócio do cadastro de times.
    // a interação visual fica inteiramente na TimeView (item Bônus: camada View);
    // o fluxo de CRUD reaproveita o método template definido em BaseCRUD (item Bônus: herança)
    internal class TimeController : BaseCRUD<TimeModel, string>
    {
        private TimeView _view;

        // referências usadas apenas para a regra de integridade referencial na exclusão
        // (não pode excluir um time vinculado a jogadores ou partidas). são definidas
        // depois da construção, pois os três controllers se referenciam mutuamente
        private JogadorController _jogadorController;
        private PartidaController _partidaController;


        public TimeController(int col, int row, Tela tela) : base(tela, "times.txt")
        {
            this._view = new TimeView(col, row);
        }


        // injeção tardia das dependências cruzadas, chamada uma única vez pelo Program.cs
        // depois que todos os controllers já foram criados
        public void DefinirDependencias(JogadorController jogadorController, PartidaController partidaController)
        {
            this._jogadorController = jogadorController;
            this._partidaController = partidaController;
        }


        protected override string GetKey(TimeModel registro)
        {
            return registro.Codigo;
        }

        protected override List<TimeModel> CriarRegistrosPadrao()
        {
            // dois times pré-carregados, para que o registro de partidas e os relatórios
            // já tenham dados suficientes para serem demonstrados em uma primeira execução
            return new List<TimeModel>
            {
                new TimeModel("T001", "Atlético GolPro", "Florianópolis"),
                new TimeModel("T002", "Real Cordilheira", "Joinville")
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

        protected override TimeModel EnterData(string codigo)
        {
            return this._view.EnterData(codigo);
        }

        protected override void UpdateData(TimeModel destino, TimeModel origem)
        {
            destino.Nome = origem.Nome;
            destino.Cidade = origem.Cidade;
        }

        protected override void ShowData(TimeModel registro)
        {
            this._view.ShowData(registro);
        }

        protected override int LinhaPrompt() { return this._view.LinhaPrompt; }
        protected override int ColIniPrompt() { return this._view.ColIniPrompt; }
        protected override int ColFimPrompt() { return this._view.ColFimPrompt; }


        // regra de negócio: um time só pode ser excluído se não houver jogador vinculado
        // a ele e nenhuma partida registrada envolvendo esse time
        protected override bool PermiteExcluir(TimeModel registro, out string mensagemErro)
        {
            bool temJogador = this._jogadorController.Registros
                .Any(j => j.TimeCodigo == registro.Codigo);
            if (temJogador)
            {
                mensagemErro = "Não é possível excluir: há jogadores vinculados a este time.";
                return false;
            }

            bool temPartida = this._partidaController.Registros
                .Any(p => p.TimeCasaCodigo == registro.Codigo || p.TimeVisitanteCodigo == registro.Codigo);
            if (temPartida)
            {
                mensagemErro = "Não é possível excluir: há partidas registradas para este time.";
                return false;
            }

            mensagemErro = null;
            return true;
        }


        protected override string Serialize(TimeModel registro)
        {
            return string.Join("|", registro.Codigo, registro.Nome, registro.Cidade);
        }

        protected override TimeModel Deserialize(string linha)
        {
            string[] partes = linha.Split('|');
            return new TimeModel(partes[0], partes[1], partes[2]);
        }

    }
}
