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
    public partial class Vagas : Form
    {
        public Vagas()
        {
            InitializeComponent();
            InitializeGrelha();
        }

        private void InitializeGrelha()
        {
            //Colunas
            dataGridViewEntradas.ColumnCount = 6;
            dataGridViewEntradas.Columns[0].Name = "Id";
            dataGridViewEntradas.Columns[1].Name = "Data Entrada";
            dataGridViewEntradas.Columns[2].Name = "Id Veículo";
            dataGridViewEntradas.Columns[3].Name = "Id Cliente";
            dataGridViewEntradas.Columns[4].Name = "Id Vaga";
            dataGridViewEntradas.Columns[5].Name = "Id tarifa";

            //Formatação das colunas
            dataGridViewEntradas.Columns[0].Width = 100;
            dataGridViewEntradas.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEntradas.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewEntradas.Columns[1].Width = 250;
            dataGridViewEntradas.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEntradas.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewEntradas.Columns[2].Width = 100;
            dataGridViewEntradas.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEntradas.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewEntradas.Columns[3].Width = 100;
            dataGridViewEntradas.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEntradas.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewEntradas.Columns[4].Width = 100;
            dataGridViewEntradas.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEntradas.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewEntradas.Columns[5].Width = 82;
            dataGridViewEntradas.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEntradas.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;


            //Colunas Read Only (apenas pode alterar a Quantidade)
            dataGridViewEntradas.Columns[0].ReadOnly = false;
            dataGridViewEntradas.Columns[1].ReadOnly = false;
            dataGridViewEntradas.Columns[2].ReadOnly = false;
            dataGridViewEntradas.Columns[3].ReadOnly = false;
            dataGridViewEntradas.Columns[4].ReadOnly = false;
            dataGridViewEntradas.Columns[5].ReadOnly = false;



            //Não permitir adicionar linhas
            dataGridViewEntradas.AllowUserToAddRows = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PreencherDataGridView()
        {
            // Query para buscar os dados
            string query = "SELECT id_entrada_saida, data_entrada, id_veiculo, id_cliente, id_vaga, id_tarifa FROM Entrada_Saida";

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
                            dataGridViewEntradas.Rows.Clear();

                            // Adicionar linhas ao DataGridView com os dados do banco
                            while (reader.Read())
                            {
                                string[] row = new string[]
                                {
                            reader["id_entrada_saida"].ToString(),
                            reader["data_entrada"].ToString(),
                            reader["id_veiculo"].ToString(),
                            reader["id_cliente"].ToString(),
                            reader["id_vaga"].ToString(),
                            reader["id_tarifa"].ToString()
                                };

                                dataGridViewEntradas.Rows.Add(row);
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

        private void Vagas_Load(object sender, EventArgs e)
        {
            PreencherDataGridView();
        }

        private void btnaddentrada_Click(object sender, EventArgs e)
        {
            Entrada entrada = new Entrada();
            this.Hide();
            entrada.Show();
        }

        private void btnregsaida_Click(object sender, EventArgs e)
        {
            RegistrarSaida();
        }

        private decimal ObterPrecoTarifa(int idTarifa)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();
                    string query = @"SELECT valor_hora FROM Tarifa WHERE id_tarifa = @IdTarifa";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdTarifa", idTarifa);

                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            return Convert.ToDecimal(result);
                        }
                        else
                        {
                            throw new Exception("Preço da tarifa não encontrado.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao obter preço da tarifa: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0; // Retorna 0 caso ocorra erro
            }
        }

        private void RegistrarSaida()
        {
            try
            {
                // Verifica se uma linha foi selecionada
                if (dataGridViewEntradas.SelectedRows.Count > 0)
                {
                    // Obtém a linha selecionada
                    DataGridViewRow selectedRow = dataGridViewEntradas.SelectedRows[0];

                    // Obtém os dados necessários da linha
                    int idEntrada = Convert.ToInt32(selectedRow.Cells["Id"].Value); 
                    DateTime dataEntrada = Convert.ToDateTime(selectedRow.Cells["Data Entrada"].Value);
                    int idTarifa = Convert.ToInt32(selectedRow.Cells["Id tarifa"].Value);

                    // Calcula os valores necessários
                    DateTime dataSaida = DateTime.Now; 
                    TimeSpan tempoTotal = dataSaida - dataEntrada;
                    string tempoTotalFormatado = tempoTotal.ToString(@"hh\:mm\:ss");

                    // Consulta para obter o preço da tarifa com base no idTarifa
                    decimal precoTarifa = ObterPrecoTarifa(idTarifa); 
                    decimal custoTotal = (decimal)tempoTotal.TotalHours * precoTarifa; 

                    // Atualiza a base de dados
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    {
                        connection.Open();
                        string query = @"UPDATE Entrada_Saida
                                 SET data_saida = @DataSaida,
                                     tempo_total = @TempoTotal,
                                     custo_total = @CustoTotal
                                 WHERE id_entrada_saida = @IdEntradaSaida";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Passa os parâmetros
                            command.Parameters.AddWithValue("@DataSaida", dataSaida);
                            command.Parameters.AddWithValue("@TempoTotal", tempoTotalFormatado);
                            command.Parameters.AddWithValue("@CustoTotal", custoTotal);
                            command.Parameters.AddWithValue("@IdEntradaSaida", idEntrada);

                            // Executa o comando
                            command.ExecuteNonQuery();
                        }
                    }

                    dataGridViewEntradas.Rows.Remove(selectedRow);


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

        private void btnprocuveiculo_Click(object sender, EventArgs e)
        {
            
            Saidas saidas = new Saidas();
            this.Hide();
            saidas.Show();
        }

        private void btnformclientes_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes();
            this.Hide();
            clientes.Show();
        }

        private void btnformreservas_Click(object sender, EventArgs e)
        {
            ConsultaReservas reserva = new ConsultaReservas();
            this.Hide();
            reserva.Show();
        }

        private void dataGridViewEntradas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnformpagamentos_Click(object sender, EventArgs e)
        {
            Form1 pagamentos = new Form1();
            this.Hide();
            pagamentos.Show();
        }
    }
}
