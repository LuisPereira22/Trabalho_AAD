using GestaoEstacionamento.classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestaoEstacionamento
{
    public partial class Clientes : Form
    {
        public Clientes()
        {
            InitializeComponent();
            InitializeGrelha();
        }

        private void InitializeGrelha()
        {
            //Colunas
            dataGridViewClientes.ColumnCount = 4;
            dataGridViewClientes.Columns[0].Name = "Id";
            dataGridViewClientes.Columns[1].Name = "Nome";
            dataGridViewClientes.Columns[2].Name = "Email";
            dataGridViewClientes.Columns[3].Name = "Telefone";

            //Formatação das colunas
            dataGridViewClientes.Columns[0].Width = 110;
            dataGridViewClientes.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewClientes.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewClientes.Columns[1].Width = 150;
            dataGridViewClientes.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewClientes.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewClientes.Columns[2].Width = 200;
            dataGridViewClientes.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewClientes.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewClientes.Columns[3].Width = 140;
            dataGridViewClientes.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewClientes.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


            //Colunas Read Only (apenas pode alterar a Quantidade)
            dataGridViewClientes.Columns[0].ReadOnly = false;
            dataGridViewClientes.Columns[1].ReadOnly = false;
            dataGridViewClientes.Columns[2].ReadOnly = false;
            dataGridViewClientes.Columns[3].ReadOnly = false;



            //Não permitir adicionar linhas
            dataGridViewClientes.AllowUserToAddRows = true;
        }

        private void PreencherDataGridView()
        {
            // Query para buscar os dados
            string query = "SELECT id_cliente, nome, email, telefone FROM Clientes";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Limpar o DataGridView antes de preencher
                            dataGridViewClientes.Rows.Clear();

                            // Adicionar linhas ao DataGridView com os dados do banco
                            while (reader.Read())
                            {
                                string[] row = new string[]
                                {
                            reader["id_cliente"].ToString(),
                            reader["nome"].ToString(),
                            reader["email"].ToString(),
                            reader["telefone"].ToString(),
                                };

                                dataGridViewClientes.Rows.Add(row);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao preencher o DataGridView: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnentradasesaidas_Click(object sender, EventArgs e)
        {
            Vagas vagas = new Vagas();
            this.Hide();
            vagas.Show();
        }

        private void dataGridViewClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Clientes_Load(object sender, EventArgs e)
        {
            PreencherDataGridView();
        }

        private void btnregistar_Click(object sender, EventArgs e)
        {
            NovoCliente novocliente = new NovoCliente();
            this.Hide();
            novocliente.Show();
        }

        private void RemoverCLiente()
        {
            try
            {
                // Verifica se uma linha foi selecionada
                if (dataGridViewClientes.SelectedRows.Count > 0)
                {
                    // Obtém a linha selecionada
                    DataGridViewRow selectedRow = dataGridViewClientes.SelectedRows[0];

                    // Obtém os dados necessários da linha
                    int idCliente = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                    string NomeCliente = Convert.ToString(selectedRow.Cells["Nome"].Value);
                    string EmailCLiente = Convert.ToString(selectedRow.Cells["Email"].Value);
                    string TelefoneCLiente = Convert.ToString(selectedRow.Cells["Telefone"].Value);


                    // Atualiza a base de dados
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    {
                        connection.Open();
                        string query1 = @"DELETE FROM Veículo WHERE id_cliente = @idCliente";
                        string query = @"DELETE FROM Clientes WHERE id_cliente = @idCliente AND nome = @NomeCliente AND email = @EmailCLiente AND telefone = @TelefoneCliente";

                        using (SqlCommand cmd = new SqlCommand(query1, connection))
                        {
                            cmd.Parameters.AddWithValue("@idCliente", idCliente);
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Passa os parâmetros
                            command.Parameters.AddWithValue("@idCliente", idCliente);
                            command.Parameters.AddWithValue("@NomeCliente", NomeCliente);
                            command.Parameters.AddWithValue("@EmailCLiente", EmailCLiente);
                            command.Parameters.AddWithValue("@TelefoneCliente", TelefoneCLiente);

                            // Executa o comando
                            command.ExecuteNonQuery();
                        }
                    }

                    dataGridViewClientes.Rows.Remove(selectedRow);


                    MessageBox.Show("Saída registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Por favor, selecione uma linha para registrar a saída.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao registrar saída: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RemoverCLiente();
        }

        private void button3_Click(object sender, EventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewClientes.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridViewClientes.SelectedRows[0];

                    string nome = selectedRow.Cells["Nome"].Value.ToString();
                    string email = selectedRow.Cells["Email"].Value.ToString();
                    string telefone = selectedRow.Cells["Telefone"].Value.ToString();

                    // Cria uma instância do formulário secundário e passa os dados
                    EditarCliente formEditar = new EditarCliente(nome, email, telefone);

                    // Mostra o formulário de edição
                    formEditar.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Por favor, selecione uma linha para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao abrir o formulário de edição: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnreservas_Click(object sender, EventArgs e)
        {
            ConsultaReservas reservas = new ConsultaReservas();
            this.Hide();
            reservas.Show();

        }

        private void btnpagamentos_Click(object sender, EventArgs e)
        {
            Form1 pagamentos = new Form1();
            this.Hide();
            pagamentos.Show();
        }
    }
}
