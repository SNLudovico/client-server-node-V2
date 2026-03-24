using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppU13
{
    public partial class TelaUsuarios : Form
    {
        private UsuarioService _usuarioService = new UsuarioService();
        private int idSelecionado = 0;

        public TelaUsuarios()
        {
            InitializeComponent();
        }

        private async void TelaUsuarios_Load(object sender, EventArgs e)
        {
            await AtualizarGrid();
        }

        private async Task AtualizarGrid()
        {
            try
            {
                List<Usuario> lista = await _usuarioService.ListarTodos();
                dataGridView1.DataSource = null; // Limpa o bind atual
                dataGridView1.DataSource = lista;
                ConfigurarGrade();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message);
            }
        }

        private void ConfigurarGrade()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["Id"].HeaderText = "ID";
                dataGridView1.Columns["Login"].HeaderText = "Usuário";
                dataGridView1.Columns["Perfil"].HeaderText = "Perfil";
                if (dataGridView1.Columns.Contains("Token"))
                    dataGridView1.Columns["Token"].Visible = false;
            }
        }

        // 1. O clique na grade apenas alimenta os campos e guarda o ID
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["Id"].Value);
                textBox1.Text = row.Cells["Login"].Value.ToString();
                comboBox1.SelectedItem = row.Cells["Perfil"].Value.ToString();
                // Note que aqui não alteramos o texto do button1
            }
        }

        // 2. Botão SALVAR: Exclusivo para novos cadastros (POST)
        private async void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Preencha todos os campos para cadastrar um novo usuário.");
                return;
            }

            try
            {
                // Sempre executa o Cadastrar
                bool sucesso = await _usuarioService.Cadastrar(textBox1.Text, textBox2.Text, comboBox1.Text);

                if (sucesso)
                {
                    MessageBox.Show("Usuário cadastrado com sucesso!");
                    LimparCampos();
                    await AtualizarGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }
        }

        // 3. Botão EDITAR (button3): Exclusivo para atualizações (PUT)
        private async void button3_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um usuário na tabela antes de clicar em Editar.");
                return;
            }

            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Os campos Login e Senha não podem estar vazios para editar.");
                return;
            }

            try
            {
                // Sempre executa o Atualizar usando o idSelecionado
                bool sucesso = await _usuarioService.Atualizar(idSelecionado, textBox1.Text, textBox2.Text, comboBox1.Text);

                if (sucesso)
                {
                    MessageBox.Show("Dados do usuário atualizados!");
                    LimparCampos();
                    await AtualizarGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao editar: " + ex.Message);
            }
        }

        // 4. Botão EXCLUIR: Exclusivo para remoção (DELETE)
        private async void button2_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um usuário na lista para excluir.");
                return;
            }

            var confirmacao = MessageBox.Show("Tem certeza que deseja excluir este usuário?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    bool sucesso = await _usuarioService.Excluir(idSelecionado);
                    if (sucesso)
                    {
                        MessageBox.Show("Usuário removido!");
                        LimparCampos();
                        await AtualizarGrid();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir: " + ex.Message);
                }
            }
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
        }
    }
}