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
    public partial class Saidas : Form
    {
        public Saidas()
        {
            InitializeComponent();
            InitializeGrelha();
        }

        private void InitializeGrelha()
        {
            //Colunas
            dataGridViewSaidas.ColumnCount = 9;
            dataGridViewSaidas.Columns[0].Name = "Id";
            dataGridViewSaidas.Columns[1].Name = "Data Entrada";
            dataGridViewSaidas.Columns[2].Name = "Data Saida";
            dataGridViewSaidas.Columns[3].Name = "Tempo Total";
            dataGridViewSaidas.Columns[4].Name = "Custo Total";
            dataGridViewSaidas.Columns[5].Name = "Id Veículo";
            dataGridViewSaidas.Columns[6].Name = "Id Cliente";
            dataGridViewSaidas.Columns[7].Name = "Id Vaga";
            dataGridViewSaidas.Columns[8].Name = "Id tarifa";

            //Formatação das colunas
            dataGridViewSaidas.Columns[0].Width = 30;
            dataGridViewSaidas.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSaidas.Columns[1].Width = 152;
            dataGridViewSaidas.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSaidas.Columns[2].Width = 151;
            dataGridViewSaidas.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSaidas.Columns[3].Width = 100;
            dataGridViewSaidas.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSaidas.Columns[4].Width = 100;
            dataGridViewSaidas.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSaidas.Columns[5].Width = 50;
            dataGridViewSaidas.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSaidas.Columns[6].Width = 50;
            dataGridViewSaidas.Columns[6].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSaidas.Columns[7].Width = 50;
            dataGridViewSaidas.Columns[7].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewSaidas.Columns[8].Width = 50;
            dataGridViewSaidas.Columns[8].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewSaidas.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


            //Colunas Read Only (apenas pode alterar a Quantidade)
            dataGridViewSaidas.Columns[0].ReadOnly = false;
            dataGridViewSaidas.Columns[1].ReadOnly = false;
            dataGridViewSaidas.Columns[2].ReadOnly = false;
            dataGridViewSaidas.Columns[3].ReadOnly = false;
            dataGridViewSaidas.Columns[4].ReadOnly = false;
            dataGridViewSaidas.Columns[5].ReadOnly = false;
            dataGridViewSaidas.Columns[6].ReadOnly = false;
            dataGridViewSaidas.Columns[7].ReadOnly = false;
            dataGridViewSaidas.Columns[8].ReadOnly = false;
 



            //Não permitir adicionar linhas
            dataGridViewSaidas.AllowUserToAddRows = true;
        }

        private void PreencherDataGridViewSaidas()
        {
            // Query para buscar apenas os registros que têm os dados de saída preenchidos
            string query = @"SELECT id_entrada_saida, data_entrada, data_saida, tempo_total, custo_total, id_veiculo, id_cliente, id_vaga, id_tarifa 
                     FROM Entrada_Saida
                     WHERE data_saida IS NOT NULL AND tempo_total IS NOT NULL AND custo_total IS NOT NULL";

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
                            dataGridViewSaidas.Rows.Clear();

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

                                dataGridViewSaidas.Rows.Add(row);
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

        private void Saidas_Load(object sender, EventArgs e)
        {
            PreencherDataGridViewSaidas();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Vagas vagas = new Vagas();
            this.Hide();
            vagas.Show();
        }
    }
}
