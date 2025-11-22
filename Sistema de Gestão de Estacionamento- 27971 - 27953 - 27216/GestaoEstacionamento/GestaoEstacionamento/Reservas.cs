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
    public partial class ConsultaReservas : Form
    {
        public ConsultaReservas()
        {
            InitializeComponent();
            InitializeGrelhaReserva();
        }

        private void InitializeGrelhaReserva()
        {
            //Colunas
            dataGridViewReservas.ColumnCount = 5;
            dataGridViewReservas.Columns[0].Name = "idReserva";
            dataGridViewReservas.Columns[1].Name = "dataInicio";
            dataGridViewReservas.Columns[2].Name = "dataFim";
            dataGridViewReservas.Columns[3].Name = "valorPago";
            dataGridViewReservas.Columns[4].Name = "idCliente";

            //Formatação das colunas
            dataGridViewReservas.Columns[0].Width = 110;
            dataGridViewReservas.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewReservas.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewReservas.Columns[1].Width = 150;
            dataGridViewReservas.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewReservas.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewReservas.Columns[2].Width = 200;
            dataGridViewReservas.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewReservas.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewReservas.Columns[3].Width = 140;
            dataGridViewReservas.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewReservas.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewReservas.Columns[4].Width = 140;
            dataGridViewReservas.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewReservas.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //Colunas Read Only (apenas pode alterar a Quantidade)
            dataGridViewReservas.Columns[0].ReadOnly = false;
            dataGridViewReservas.Columns[1].ReadOnly = false;
            dataGridViewReservas.Columns[2].ReadOnly = false;
            dataGridViewReservas.Columns[3].ReadOnly = false;
            dataGridViewReservas.Columns[4].ReadOnly = false;

            //Não permitir adicionar linhas
            dataGridViewReservas.AllowUserToAddRows = true;

        }

        private void PreencherDataGridView()
        {
            // Query para buscar os dados
            string query = "SELECT id_reserva, data_inicio, data_fim, valor_pago, id_cliente FROM Reserva";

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
                            dataGridViewReservas.Rows.Clear();

                            // Adicionar linhas ao DataGridView com os dados do banco
                            while (reader.Read())
                            {
                                string[] row = new string[]
                                {
                            reader["id_reserva"].ToString(),
                            reader["data_inicio"].ToString(),
                            reader["data_fim"].ToString(),
                            reader["valor_pago"].ToString(),
                            reader["id_cliente"].ToString()
                                };

                                dataGridViewReservas.Rows.Add(row);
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


        private void btnResvoltar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridViewEntradas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnFormclientes_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes();
            this.Hide();
            clientes.Show();
        }

        private void btnFormvagas_Click(object sender, EventArgs e)
        {
            Vagas vagas = new Vagas();
            this.Hide();
            vagas.Show();
        }

        private void btnFormpagamentos_Click(object sender, EventArgs e)
        {
            Form1 pagamentos = new Form1();
            this.Hide();
            pagamentos.Show();
        }

        public void RemoveReservas()
        {
            try
            {
                if (dataGridViewReservas.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridViewReservas.SelectedRows[0];

                    int idReserva = Convert.ToInt32(selectedRow.Cells["idReserva"].Value);

                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    {
                        connection.Open();
                        string query = @"DELETE FROM Reserva WHERE id_reserva = @idReserva";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@idReserva", idReserva);

                            command.ExecuteNonQuery();
                        }
                    }

                    dataGridViewReservas.Rows.Remove(selectedRow);


                    MessageBox.Show("Reserva removida com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Por favor, selecione uma linha para registrar a reserva.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao remover reserva: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddentrada_Click(object sender, EventArgs e)
        {
            NovaReserva novaReserva = new NovaReserva();
            this.Hide();
            novaReserva.Show();
        }

        private void ConsultaReservas_Load(object sender, EventArgs e)
        {
            PreencherDataGridView();
        }

        private void btnAtzreserva_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewReservas.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dataGridViewReservas.SelectedRows[0];

                    string idReserva = selectedRow.Cells["idReserva"].Value.ToString();

                    // Cria uma instância do formulário secundário e passa os dados
                    Atualizar_Reserva formatualizar = new Atualizar_Reserva(idReserva);

                    // Mostra o formulário de edição
                    formatualizar.ShowDialog();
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

        private void btnRmvreserva_Click(object sender, EventArgs e)
        {
            RemoveReservas();
        }
    }
}
