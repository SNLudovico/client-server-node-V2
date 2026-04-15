using System;
using System.Windows.Forms;

namespace AppU13
{
    public partial class TelaGerencial : Form
    {
        public TelaGerencial()
        {
            InitializeComponent();
        }

        private void TelaGerencial_Load(object sender, EventArgs e)
        {
            // Verifica se a sessão existe antes de acessar para evitar erros no Designer
            if (Sessao.UsuarioLogado != null)
            {
                this.Text = $"Usuário Logado: {Sessao.UsuarioLogado.Login} | Perfil: {Sessao.UsuarioLogado.Perfil}";
            }
        }

        // Evento que será disparado ao clicar em "Usuários" no menu
        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            TelaUsuarios tela = new TelaUsuarios();
            tela.ShowDialog();
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TelaProdutos tela = new TelaProdutos();
            tela.ShowDialog();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TelaClientes tela = new TelaClientes();
            tela.ShowDialog();
        }
    }
}