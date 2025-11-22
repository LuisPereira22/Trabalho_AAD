using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using GestaoEstacionamento.classes;

namespace GestaoEstacionamento
{
    public partial class Entrada : Form
    {
        public Entrada()
        {
            InitializeComponent();
        }

        private void btninserirentrada_Click(object sender, EventArgs e)
        {
            // Validações básicas para os campos de entrada
            if (string.IsNullOrWhiteSpace(txtidentrada.Text) ||
                string.IsNullOrWhiteSpace(txtidcliente.Text) ||
                string.IsNullOrWhiteSpace(txtidveiculo.Text) ||
                string.IsNullOrWhiteSpace(txtidvaga.Text) ||
                string.IsNullOrWhiteSpace(txtidtarifa.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obter os valores das TextBoxes
            int idEntradaSaida, idCliente, idVeiculo, idVaga, idTarifa;
            if (!int.TryParse(txtidentrada.Text, out idEntradaSaida) ||
                !int.TryParse(txtidcliente.Text, out idCliente) ||
                !int.TryParse(txtidveiculo.Text, out idVeiculo) ||
                !int.TryParse(txtidvaga.Text, out idVaga) ||
                !int.TryParse(txtidtarifa.Text, out idTarifa))
            {
                MessageBox.Show("Por favor, insira valores válidos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Data de registro
            DateTime dataEntrada = DateTime.Now;

            // Query para inserir os dados na tabela Entrada_Saida
            string query = @"INSERT INTO Entrada_Saida (id_entrada_saida, id_cliente, id_veiculo, id_vaga, id_tarifa, data_entrada) 
                     VALUES (@idEntradaSaida, @idCliente, @idVeiculo, @idVaga, @idTarifa, @dataEntrada)";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adicionar parâmetros
                        command.Parameters.AddWithValue("@idEntradaSaida", idCliente);
                        command.Parameters.AddWithValue("@idCliente", idCliente);
                        command.Parameters.AddWithValue("@idVeiculo", idVeiculo);
                        command.Parameters.AddWithValue("@idVaga", idVaga);
                        command.Parameters.AddWithValue("@idTarifa", idTarifa);
                        command.Parameters.AddWithValue("@dataEntrada", dataEntrada);

                        // Executar a query
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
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
                MessageBox.Show($"Erro ao registrar a entrada: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Vagas vagas = new Vagas();
            this.Hide();
            vagas.Show();
        }

        private void btnmostrarnome_Click(object sender, EventArgs e)
        {
            // Verificar se o campo IdCliente está preenchido
            if (string.IsNullOrWhiteSpace(txtidcliente.Text))
            {
                MessageBox.Show("Por favor, insira o ID do Cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obter o ID do cliente da TextBox
            int idCliente;
            if (!int.TryParse(txtidcliente.Text, out idCliente))
            {
                MessageBox.Show("Por favor, insira um ID válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Consulta para buscar o nome do cliente
            string query = "SELECT nome FROM Clientes WHERE id_cliente = @idCliente";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adicionar o parâmetro para a query
                        command.Parameters.AddWithValue("@idCliente", idCliente);

                        // Executar a query
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            // Preencher o nome do cliente na TextBox de nome
                            txtnome.Text = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Cliente não encontrado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtnome.Text = string.Empty; // Limpar caso o cliente não seja encontrado
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar o veiculo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnmostrarmatricula_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidveiculo.Text))
            {
                MessageBox.Show("Por favor, insira o ID do veiculo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idVeiculo;
            if (!int.TryParse(txtidveiculo.Text, out idVeiculo))
            {
                MessageBox.Show("Por favor, insira um ID válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = "SELECT matrícula FROM Veículo WHERE id_veículo = @idVeiculo";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adicionar o parâmetro para a query
                        command.Parameters.AddWithValue("@idVeiculo", idVeiculo);

                        // Executar a query
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            txtmatricula.Text = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Veiculo não encontrado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtmatricula.Text = string.Empty; // Limpar caso o cliente não seja encontrado
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar o veiculo: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnmostrarvalor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidtarifa.Text))
            {
                MessageBox.Show("Por favor, insira o ID da tarifa.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idtarifa;
            if (!int.TryParse(txtidtarifa.Text, out idtarifa))
            {
                MessageBox.Show("Por favor, insira um ID válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = "SELECT valor_hora FROM Tarifa WHERE id_tarifa = @idtarifa";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adicionar o parâmetro para a query
                        command.Parameters.AddWithValue("@idtarifa", idtarifa);

                        // Executar a query
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            txtvalorhora.Text = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show("tarifa não encontrada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtvalorhora.Text = string.Empty; // Limpar caso o cliente não seja encontrado
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar a tarifa: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnmostrarvaga_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtidvaga.Text))
            {
                MessageBox.Show("Por favor, insira o ID da vaga.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idvaga;
            if (!int.TryParse(txtidvaga.Text, out idvaga))
            {
                MessageBox.Show("Por favor, insira um ID válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = "SELECT localizacao FROM Vaga WHERE id_vaga = @idvaga";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adicionar o parâmetro para a query
                        command.Parameters.AddWithValue("@idvaga", idvaga);

                        // Executar a query
                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            txtlocalizacao.Text = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show("vaga não encontrada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtlocalizacao.Text = string.Empty; // Limpar caso o cliente não seja encontrado
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar a vaga: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Vagas vagas = new Vagas();
            this.Hide();
            vagas.Show();
        }
    }
}
