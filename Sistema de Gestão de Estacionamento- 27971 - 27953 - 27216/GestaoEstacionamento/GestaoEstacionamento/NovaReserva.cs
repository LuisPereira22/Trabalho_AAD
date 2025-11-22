using GestaoEstacionamento.classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace GestaoEstacionamento
{
    public partial class NovaReserva : Form
    {
        public NovaReserva()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            // Validações básicas para os campos de entrada
            if (string.IsNullOrWhiteSpace(txtIdRes.Text) ||
                string.IsNullOrWhiteSpace(txtIdCln.Text) ||
                string.IsNullOrWhiteSpace(txtIdVcl.Text) ||
                string.IsNullOrWhiteSpace(txtIdVaga.Text) ||
                string.IsNullOrWhiteSpace(txtIdTrf.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateTimePickerentrada.Value == DateTime.MinValue || dateTimePickersaida.Value == DateTime.MinValue)
            {
                MessageBox.Show("Por favor, selecione as datas de início e fim.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateTimePickerentrada.Value > dateTimePickersaida.Value)
            {
                MessageBox.Show("A data de início não pode ser maior que a data de fim.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obter os valores das TextBoxes
            string idReserva = txtIdRes.Text;
            string idCliente = txtIdCln.Text;
            string idVeiculo = txtIdVcl.Text;
            string idVaga = txtIdVaga.Text;
            string idTarifa = txtIdTrf.Text;
            DateTime dataI = dateTimePickerentrada.Value;
            DateTime dataF = dateTimePickersaida.Value;


            decimal valorDiario = 0;
            if(idTarifa == "1")
            {
                valorDiario = 50;
            }
            TimeSpan diferenca = dataF.Date - dataI.Date;
            int dias = Math.Max(1, (int)diferenca.TotalDays); 
            decimal valorPago = dias * valorDiario;


            string query = @"INSERT INTO Reserva (id_reserva, data_inicio, data_fim, valor_pago, id_cliente, id_veiculo, id_vaga, id_tarifa)
                     VALUES (@IdReserva, @DataInicio, @DataFim, @ValorPago, @IdCliente, @IdVeiculo, @IdVaga, @IdTarifa)";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {       
                        command.Parameters.AddWithValue("@IdReserva", idReserva);
                        command.Parameters.AddWithValue("@DataInicio", dataI);
                        command.Parameters.AddWithValue("@DataFim", dataF);
                        command.Parameters.AddWithValue("@ValorPago", valorPago);
                        command.Parameters.AddWithValue("@IdCliente", idCliente);
                        command.Parameters.AddWithValue("@IdVeiculo", idVeiculo);
                        command.Parameters.AddWithValue("@IdVaga", idVaga);
                        command.Parameters.AddWithValue("@IdTarifa", idTarifa);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Reserva inserida com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inserir a reserva: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LimparCampos()
        {
            txtIdRes.Clear();
            txtIdCln.Clear();
            txtIdVcl.Clear();
            txtIdVaga.Clear();
            txtIdTrf.Clear();
            dateTimePickerentrada.Value = DateTime.Now;
            dateTimePickersaida.Value = DateTime.Now;
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            ConsultaReservas reservas = new ConsultaReservas();
            this.Hide();
            reservas.Show();
        }

        private void NovaReserva_Load(object sender, EventArgs e)
        {
           
        }
    }
}
