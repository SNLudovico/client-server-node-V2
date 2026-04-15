using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppU13
{
    public partial class TelaClientes : Form
    {
        private ClienteService _clienteService = new ClienteService();
        private int idSelecionado = 0;
        public TelaClientes()
        {
            InitializeComponent();
        }

        private async void TelaClientes_Load(object sender, EventArgs e)
        {
            await AtualizarGrid();
        }
        private async Task AtualizarGrid()
        {
            try
            {
                List<Cliente> lista = await _clienteService.ListarTodos();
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
                dataGridView1.Columns["id"].HeaderText = "ID";
                dataGridView1.Columns["nome"].HeaderText = "Nome";
                dataGridView1.Columns["cpf_cnpj"].HeaderText = "CPF";
                dataGridView1.Columns["telefone"].HeaderText = "Telefon";
                dataGridView1.Columns["endereco"].HeaderText = "Endereço";
                if (dataGridView1.Columns.Contains("Token"))
                    dataGridView1.Columns["Token"].Visible = false;
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
          
            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id"].Value);
                textBox1.Text = row.Cells["nome"].Value.ToString();
                textBox2.Text = row.Cells["cpf_cnpj"].Value.ToString();
                textBox3.Text = row.Cells["telefone"].Value.ToString();
                textBox4.Text = row.Cells["endereco"].Value.ToString();

            }
          
        }

        private async void button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Preencha todos os campos para cadastrar um novo usuário.");
                return;
            }

            try
            {
                // Sempre executa o Cadastrar
                bool sucesso = await _clienteService.Cadastrar(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);

                if (sucesso)
                {
                    MessageBox.Show("Produto cadastrado com sucesso!");
                    LimparCampos();
                    await AtualizarGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }

        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        private async void button3_Click(object sender, EventArgs e)
        {

            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um cliente na tabela antes de clicar em Editar.");
                return;
            }

            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Os campos Login e Senha não podem estar vazios para editar.");
                return;
            }

            try
            {
                // Sempre executa o Atualizar usando o idSelecionado
                bool sucesso = await _clienteService.Atualizar(idSelecionado, textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);

                if (sucesso)
                {
                    MessageBox.Show("Dados do cliente atualizado!");
                    LimparCampos();
                    await AtualizarGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao editar: " + ex.Message);
            }

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um produto na lista para excluir.");
                return;
            }

            var confirmacao = MessageBox.Show("Tem certeza que deseja excluir este produto?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    bool sucesso = await _clienteService.Excluir(idSelecionado);
                    if (sucesso)
                    {
                        MessageBox.Show("Produto removido!");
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
    }
}
