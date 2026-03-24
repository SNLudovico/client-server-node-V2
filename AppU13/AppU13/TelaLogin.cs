using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace AppU13
{
    public partial class TelaLogin : Form
    {
        private AuthService authService = new AuthService();

        public TelaLogin() { InitializeComponent(); }

        private async void button1_Click(object sender, EventArgs e)
        {
            await RealizarLogin(textBox1.Text, textBox2.Text);
        }

        public async Task RealizarLogin(string login, string senha)
        {
            var usuario = await authService.Autenticar(login, senha);


            if (usuario != null && !string.IsNullOrEmpty(usuario.Token))
            {
                Sessao.IniciarSessao(usuario);

                // Lógica de Redirecionamento por Perfil
                if (usuario.Perfil == "Gerente")
                {
                    TelaGerencial tela = new TelaGerencial();
                    tela.Show();
                }
                else if (usuario.Perfil == "Caixa")
                {
                    TelaOperacionalCaixa tela = new TelaOperacionalCaixa();
                    tela.Show();
                }

                this.Hide(); // Esconde a tela de login
            }
            else
            {
                MessageBox.Show("Acesso negado. Verifique as credenciais.");
            }
        }
    }
}