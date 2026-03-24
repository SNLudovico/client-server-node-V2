using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppU13
{
    public partial class TelaOperacionalCaixa : Form
    {
        public TelaOperacionalCaixa()
        {
            InitializeComponent();
        }

        private void TelaOperacionalCaixa_Load(object sender, EventArgs e)
        {
            label1.Text = $"Usuário Logado: {Sessao.UsuarioLogado.Login} | Perfil: {Sessao.UsuarioLogado.Perfil}";
        }
    }
}
