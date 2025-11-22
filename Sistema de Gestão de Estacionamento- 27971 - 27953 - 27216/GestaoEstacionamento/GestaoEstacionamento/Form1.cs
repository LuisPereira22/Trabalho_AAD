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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeGrelha();
        }

        private void InitializeGrelha()
        {
            //Colunas
            dataGridViewporpagar.ColumnCount = 9;
            dataGridViewporpagar.Columns[0].Name = "Id";
            dataGridViewporpagar.Columns[1].Name = "Data Entrada";
            dataGridViewporpagar.Columns[2].Name = "Data Saida";
            dataGridViewporpagar.Columns[3].Name = "Tempo Total";
            dataGridViewporpagar.Columns[4].Name = "Custo Total";
            dataGridViewporpagar.Columns[5].Name = "Id Veículo";
            dataGridViewporpagar.Columns[6].Name = "Id Cliente";
            dataGridViewporpagar.Columns[7].Name = "Id Vaga";
            dataGridViewporpagar.Columns[8].Name = "Id tarifa";

            //Formatação das colunas
            dataGridViewporpagar.Columns[0].Width = 30;
            dataGridViewporpagar.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewporpagar.Columns[1].Width = 152;
            dataGridViewporpagar.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewporpagar.Columns[2].Width = 151;
            dataGridViewporpagar.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewporpagar.Columns[3].Width = 100;
            dataGridViewporpagar.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewporpagar.Columns[4].Width = 100;
            dataGridViewporpagar.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewporpagar.Columns[5].Width = 50;
            dataGridViewporpagar.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewporpagar.Columns[6].Width = 50;
            dataGridViewporpagar.Columns[6].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewporpagar.Columns[7].Width = 50;
            dataGridViewporpagar.Columns[7].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewporpagar.Columns[8].Width = 50;
            dataGridViewporpagar.Columns[8].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewporpagar.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


            //Colunas Read Only (apenas pode alterar a Quantidade)
            dataGridViewporpagar.Columns[0].ReadOnly = false;
            dataGridViewporpagar.Columns[1].ReadOnly = false;
            dataGridViewporpagar.Columns[2].ReadOnly = false;
            dataGridViewporpagar.Columns[3].ReadOnly = false;
            dataGridViewporpagar.Columns[4].ReadOnly = false;
            dataGridViewporpagar.Columns[5].ReadOnly = false;
            dataGridViewporpagar.Columns[6].ReadOnly = false;
            dataGridViewporpagar.Columns[7].ReadOnly = false;
            dataGridViewporpagar.Columns[8].ReadOnly = false;




            //Não permitir adicionar linhas
            dataGridViewporpagar.AllowUserToAddRows = true;
        }

        private void PreencherDataGridViewSaidas()
        {
            // Query para buscar apenas os registros que têm os dados de saída preenchidos
            string query = @"SELECT id_entrada_saida, data_entrada, data_saida, tempo_total, custo_total, id_veiculo, id_cliente, id_vaga, id_tarifa 
                     FROM Entrada_Saida
                     WHERE data_saida IS NOT NULL AND tempo_total IS NOT NULL AND custo_total IS NOT NULL AND custo_total > 0";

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
                            dataGridViewporpagar.Rows.Clear();

                            // Adicionar linhas ao DataGridView com os dados do banco
                            while (reader.Read())
                            {
                                string[] row = new string[]
                                {
                            reader["id_entrada_saida"].ToString(),
                            reader["data_entrada"].ToString(),
                            reader["data_saida"].ToString(),
                            reader["tempo_total"].ToString(),
                            reader["custo_total"].ToString(),
                            reader["id_veiculo"].ToString(),
                            reader["id_cliente"].ToString(),
                            reader["id_vaga"].ToString(),
                            reader["id_tarifa"].ToString()
                                };

                                dataGridViewporpagar.Rows.Add(row);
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

        private void btnreservas_Click(object sender, EventArgs e)
        {
            ConsultaReservas reservas = new ConsultaReservas();
            this.Hide();
            reservas.Show();
        }

        private void btnentradassaidas_Click(object sender, EventArgs e)
        {
            Vagas vagas = new Vagas();
            this.Hide();
            vagas.Show();
        }

        private void btnclientes_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes();
            this.Hide();
            clientes.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PreencherDataGridViewSaidas();
        }

        private void btnpagar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewporpagar.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridViewporpagar.SelectedRows[0];

                    string data = selectedRow.Cells["Data Saida"].Value.ToString();
                    string tempo = selectedRow.Cells["Tempo Total"].Value.ToString();
                    string custo = selectedRow.Cells["Custo Total"].Value.ToString();
                    string idcliente = selectedRow.Cells["Id Cliente"].Value.ToString();
                    string idsaida = selectedRow.Cells["Id"].Value.ToString();

                    // Cria uma instância do formulário secundário e passa os dados
                    Pagar formpagar = new Pagar(data, tempo, custo, idcliente, idsaida);

                    // Mostra o formulário de edição
                    formpagar.ShowDialog();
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

        private void btnverpagamentos_Click(object sender, EventArgs e)
        {
            VerPagamentos verpagamentos = new VerPagamentos();
            this.Hide();
            verpagamentos.Show();
        }
    }
}
