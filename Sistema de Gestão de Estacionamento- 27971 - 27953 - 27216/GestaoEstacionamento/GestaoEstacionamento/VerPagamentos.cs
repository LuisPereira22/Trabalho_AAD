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
    public partial class VerPagamentos : Form
    {
        public VerPagamentos()
        {
            InitializeComponent();
            InitializeGrelha();
        }

        private void InitializeGrelha()
        {
            //Colunas
            dataGridView1.ColumnCount = 6;
            dataGridView1.Columns[0].Name = "Id";
            dataGridView1.Columns[1].Name = "Data Pagamento";
            dataGridView1.Columns[2].Name = "Valor";
            dataGridView1.Columns[3].Name = "Id Cliente";
            dataGridView1.Columns[4].Name = "Id Saída";
            dataGridView1.Columns[5].Name = "Método de Pagamento";

            //Formatação das colunas
            dataGridView1.Columns[0].Width = 30;
            dataGridView1.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[1].Width = 182;
            dataGridView1.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[2].Width = 151;
            dataGridView1.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[3].Width = 100;
            dataGridView1.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[4].Width = 100;
            dataGridView1.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[5].Width = 170;
            dataGridView1.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;



            //Colunas Read Only (apenas pode alterar a Quantidade)
            dataGridView1.Columns[0].ReadOnly = false;
            dataGridView1.Columns[1].ReadOnly = false;
            dataGridView1.Columns[2].ReadOnly = false;
            dataGridView1.Columns[3].ReadOnly = false;
            dataGridView1.Columns[4].ReadOnly = false;
            dataGridView1.Columns[5].ReadOnly = false;




            //Não permitir adicionar linhas
            dataGridView1.AllowUserToAddRows = true;
        }

        private void PreencherDataGridViewPagamentos()
        {
            // Query para buscar apenas os registros que têm os dados de saída preenchidos
            string sql = @"SELECT p.id_pagamento, p.data_pagamento, p.valor, p.id_cliente, p.id_entrada_saida, mp.descricao AS metodo_pagamento
                FROM 
                    Pagamento p
                JOIN 
                    metodo_pagamento mp
                ON 
                    p.id_metodo_pagamento = mp.id_metodo_pagamento";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Limpar o DataGridView antes de preencher
                            dataGridView1.Rows.Clear();

                            // Adicionar linhas ao DataGridView com os dados do banco
                            while (reader.Read())
                            {
                                string[] row = new string[]
                                {
                            reader["id_pagamento"].ToString(),
                            reader["data_pagamento"].ToString(),
                            reader["valor"].ToString(),
                            reader["id_cliente"].ToString(),
                            reader["id_entrada_saida"].ToString(),
                            reader["metodo_pagamento"].ToString(),
                                };

                                dataGridView1.Rows.Add(row);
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

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Form1 pagamentos = new Form1();
            this.Hide();
            pagamentos.Show();
        }

        private void VerPagamentos_Load(object sender, EventArgs e)
        {
            PreencherDataGridViewPagamentos();
        }
    }
}
