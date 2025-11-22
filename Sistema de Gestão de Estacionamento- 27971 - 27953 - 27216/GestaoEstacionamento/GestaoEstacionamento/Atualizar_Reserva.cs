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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace GestaoEstacionamento
{
    public partial class Atualizar_Reserva : Form
    {
        public Atualizar_Reserva(string idReserva)
        {
            InitializeComponent();

            txtidreserva.Text = idReserva;
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            ConsultaReservas reserva = new ConsultaReservas();
            this.Hide();
            reserva.Show();
        }

        private void btnatualizar_Click(object sender, EventArgs e)
        {
            AtualizarReserva();
        }

        private void AtualizarReserva()
        {
            try
            {
                // Obter os valores das TextBoxes
                int IdCliente, idVeiculo, idVaga, idTarifa, idReserva;
                DateTime dataentrada = newDateTimeentrada.Value;
                DateTime datasaida = newDateTimeSaida.Value;

                if (!int.TryParse(newtxtidcliente.Text, out IdCliente))
                {
                    MessageBox.Show("O ID do cliente deve ser um número válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!int.TryParse(newtxtidveiculo.Text, out idVeiculo))
                {
                    MessageBox.Show("O ID do veiculo deve ser um número válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(newtxtidvaga.Text, out idVaga))
                {
                    MessageBox.Show("O ID da vaga deve ser um número válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(newtxtidtarifa.Text, out idTarifa))
                {
                    MessageBox.Show("O ID da tarifa deve ser um número válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(txtidreserva.Text, out idReserva))
                {
                    MessageBox.Show("O ID da reserva deve ser um número válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // Atualiza a base de dados
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Reserva
                                 SET id_cliente = @idCliente,
                                     id_veiculo = @idVeiculo,
                                     id_vaga = @idVaga,
                                     id_tarifa = @idTarifa,
                                     data_inicio = @dataInicio,
                                     data_fim = @dataFim
                                 WHERE id_reserva = @idReserva";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Passa os parâmetros
                        command.Parameters.AddWithValue("@idCliente", IdCliente);
                        command.Parameters.AddWithValue("@idVeiculo", idVeiculo);
                        command.Parameters.AddWithValue("@idVaga", idVaga);
                        command.Parameters.AddWithValue("@idTarifa", idTarifa);
                        command.Parameters.AddWithValue("@dataInicio", dataentrada);
                        command.Parameters.AddWithValue("@dataFim", datasaida);
                        command.Parameters.AddWithValue("@idReserva", idReserva);

                        // Executa o comando
                        int rowsaffected = command.ExecuteNonQuery();

                        if (rowsaffected > 0)
                        {
                            MessageBox.Show("Entrada registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Erro ao registrar a entrada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao registrar saída: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ConsultaReservas reservas = new ConsultaReservas();
            this.Hide();
            reservas.Show();
        }

        private void btnmostrarreserva_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidreserva.Text))
            {
                MessageBox.Show("Por favor, insira o ID da Reserva.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idReserva;
            if (!int.TryParse(txtidreserva.Text, out idReserva))
            {
                MessageBox.Show("Por favor, insira um ID válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = "SELECT id_cliente, id_veiculo, id_vaga, id_tarifa FROM Reserva WHERE id_reserva = @idReserva";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adicionar o parâmetro para a query
                        command.Parameters.AddWithValue("@idReserva", idReserva);

                        // Executar a query
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {

                            newtxtidcliente.Text = result.ToString();
                            newtxtidveiculo.Text = result.ToString();
                            newtxtidvaga.Text = result.ToString();
                            newtxtidtarifa.Text = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Reserva não encontrada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            newtxtidcliente.Text = string.Empty;
                            newtxtidveiculo.Text = string.Empty;
                            newtxtidvaga.Text = string.Empty;
                            newtxtidtarifa.Text = string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar o veiculo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}


