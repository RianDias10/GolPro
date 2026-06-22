using System;
using System.Collections.Generic;
using System.IO;

namespace GolPro
{
    // classe genérica que implementa, via Template Method, o fluxo padrão de CRUD
    // (buscar -> exibir -> incluir/alterar/excluir com confirmação) usado por todos os
    // controllers do sistema (TimeController, JogadorController, PartidaController).
    // cada controller concreto só precisa implementar os métodos abstratos que dependem
    // da sua própria entidade; a lógica de fluxo, persistência em arquivo e localização
    // de registros fica centralizada aqui (item Bônus: herança com templates).
    //
    // TModel: classe Model da entidade (ex.: TimeModel)
    // TKey  : tipo da chave primária da entidade (ex.: string, int)
    internal abstract class BaseCRUD<TModel, TKey> where TModel : class
    {
        //
        // atributos
        //
        protected List<TModel> _registros;
        protected Tela _tela;
        private string _arquivo;

        //
        // propriedades
        //
        public List<TModel> Registros { get { return this._registros; } }




        //
        // métodos
        //
        protected BaseCRUD(Tela tela, string arquivo)
        {
            this._tela = tela;
            this._arquivo = arquivo;
            this._registros = new List<TModel>();
        }


        // ---------------------------------------------------------------
        // métodos abstratos: cada entidade concreta deve implementá-los
        // ---------------------------------------------------------------

        // retorna a chave primária de um registro
        protected abstract TKey GetKey(TModel registro);

        // monta os registros padrão usados para pré-carregar a lista quando não há arquivo
        // salvo (mínimo de um registro, podendo haver mais quando a entidade depende de
        // outra para fazer sentido em um relatório, como Partida depender de dois Times)
        protected abstract List<TModel> CriarRegistrosPadrao();

        // desenha a moldura e os rótulos do formulário (delegado à View da entidade)
        protected abstract void ShowForm();

        // lê a chave primária informada pelo usuário (delegado à View da entidade)
        protected abstract TKey EnterPrimaryKey();

        // lê os demais dados do registro, já com a chave conhecida (delegado à View da entidade)
        protected abstract TModel EnterData(TKey chave);

        // copia os dados de "origem" para "destino", preservando a chave primária
        protected abstract void UpdateData(TModel destino, TModel origem);

        // exibe os dados de um registro encontrado (delegado à View da entidade)
        protected abstract void ShowData(TModel registro);

        // posição (linha/coluna) onde a pergunta final do CRUD (alterar/excluir/voltar) é exibida
        protected abstract int LinhaPrompt();
        protected abstract int ColIniPrompt();
        protected abstract int ColFimPrompt();

        // conversão de/para o formato de texto usado na persistência em arquivo
        protected abstract string Serialize(TModel registro);
        protected abstract TModel Deserialize(string linha);


        // ---------------------------------------------------------------
        // métodos virtuais: comportamento padrão que pode ser sobrescrito
        // ---------------------------------------------------------------

        // valida regras de negócio antes de confirmar inclusão/alteração.
        // implementação padrão sempre aceita; entidades com regras (ex.: chave estrangeira)
        // devem sobrescrever este método
        protected virtual bool ValidarRegistro(TModel registro, out string mensagemErro)
        {
            mensagemErro = null;
            return true;
        }

        // indica se o registro pode ser excluído (ex.: integridade referencial).
        // implementação padrão sempre permite a exclusão
        protected virtual bool PermiteExcluir(TModel registro, out string mensagemErro)
        {
            mensagemErro = null;
            return true;
        }

        // hooks chamados após cada operação confirmada, para que entidades relacionadas
        // possam reagir (ex.: PartidaController atualiza o contador de gols dos jogadores)
        protected virtual void AoIncluir(TModel novo) { }
        protected virtual void AoAlterar(TModel registroAtual, TModel novosDados) { }
        protected virtual void AoExcluir(TModel removido) { }


        // ---------------------------------------------------------------
        // método template: fluxo padrão de CRUD, igual para todas as entidades
        // ---------------------------------------------------------------
        public virtual void CRUD()
        {
            this.ShowForm();
            TKey chave = this.EnterPrimaryKey();
            TModel encontrado = this.FindByKey(chave);

            int linha = this.LinhaPrompt();
            int ci = this.ColIniPrompt();
            int cf = this.ColFimPrompt();
            string resp, msgErro;

            if (encontrado != null)
            {
                this.ShowData(encontrado);
                resp = this._tela.Perguntar("Deseja alterar/excluir/voltar (A/E/V): ", linha, ci, cf);

                if (resp == "a")
                {
                    TModel novosDados = this.EnterData(chave);
                    if (!this.ValidarRegistro(novosDados, out msgErro))
                    {
                        this._tela.Perguntar(msgErro + " Tecle Enter: ", linha, ci, cf);
                        return;
                    }

                    resp = this._tela.Perguntar("Confirma alteração (S/N): ", linha, ci, cf);
                    if (resp == "s")
                    {
                        this.AoAlterar(encontrado, novosDados);
                        this.UpdateData(encontrado, novosDados);
                    }
                }
                else if (resp == "e")
                {
                    if (!this.PermiteExcluir(encontrado, out msgErro))
                    {
                        this._tela.Perguntar(msgErro + " Tecle Enter: ", linha, ci, cf);
                        return;
                    }

                    resp = this._tela.Perguntar("Confirma exclusão (S/N): ", linha, ci, cf);
                    if (resp == "s")
                    {
                        this.AoExcluir(encontrado);
                        this._registros.Remove(encontrado);
                    }
                }
            }
            else
            {
                resp = this._tela.Perguntar("Registro não encontrado. Deseja cadastrar (S/N): ", linha, ci, cf);
                if (resp == "s")
                {
                    TModel novo = this.EnterData(chave);
                    if (!this.ValidarRegistro(novo, out msgErro))
                    {
                        this._tela.Perguntar(msgErro + " Tecle Enter: ", linha, ci, cf);
                        return;
                    }

                    resp = this._tela.Perguntar("Confirma cadastro (S/N): ", linha, ci, cf);
                    if (resp == "s")
                    {
                        this._registros.Add(novo);
                        this.AoIncluir(novo);
                    }
                }
            }
        }


        // busca um registro pela chave primária; retorna null se não encontrado
        public TModel FindByKey(TKey chave)
        {
            for (int i = 0; i < this._registros.Count; i++)
            {
                if (this.GetKey(this._registros[i]).Equals(chave))
                    return this._registros[i];
            }
            return null;
        }


        // carrega os registros do arquivo .txt; se o arquivo não existir ou estiver vazio,
        // pré-carrega um registro padrão (conforme exigido na Nota 6)
        public void CarregarArquivo()
        {
            this._registros.Clear();

            if (!File.Exists(this._arquivo))
            {
                this._registros.AddRange(this.CriarRegistrosPadrao());
                return;
            }

            string[] linhas = File.ReadAllLines(this._arquivo);
            if (linhas.Length == 0)
            {
                this._registros.AddRange(this.CriarRegistrosPadrao());
                return;
            }

            foreach (string linha in linhas)
            {
                if (string.IsNullOrWhiteSpace(linha))
                    continue;

                try
                {
                    this._registros.Add(this.Deserialize(linha));
                }
                catch
                {
                    // ignora silenciosamente uma linha corrompida, sem interromper o carregamento
                }
            }
        }


        // grava todos os registros atuais no arquivo .txt
        public void SalvarArquivo()
        {
            List<string> linhas = new List<string>();
            foreach (TModel registro in this._registros)
                linhas.Add(this.Serialize(registro));

            File.WriteAllLines(this._arquivo, linhas);
        }

    }
}
