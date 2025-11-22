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
    public partial class NovoCliente : Form
    {
        public NovoCliente()
        {
            InitializeComponent();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes();
            this.Hide();
            clientes.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validações básicas para os campos de entrada
            if (string.IsNullOrWhiteSpace(txtid.Text) ||
                string.IsNullOrWhiteSpace(txtnome.Text) ||
                string.IsNullOrWhiteSpace(txtemail.Text) ||
                string.IsNullOrWhiteSpace(txttel.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obter os valores das TextBoxes
            int IdCliente;
            string NomeCliente, EmailCliente, TelefoneCliente;
            if (!int.TryParse(txtid.Text, out IdCliente))
            {
                MessageBox.Show("O ID do cliente deve ser um número válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            NomeCliente = txtnome.Text;
            EmailCliente = txtemail.Text;
            TelefoneCliente = txttel.Text;

            if (string.IsNullOrWhiteSpace(NomeCliente)||
                string.IsNullOrWhiteSpace(EmailCliente)||
                string.IsNullOrWhiteSpace(TelefoneCliente))
            {
                MessageBox.Show("Os campos não podem estar vazios.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // Query para inserir os dados na tabela Entrada_Saida
            string query = @"
                            INSERT INTO Clientes (id_cliente, nome, email, telefone) 
                            VALUES (@IdCliente, @NomeCliente, @EmailCliente, @TelefoneCliente);
                        ";

            try
            {
                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Adicionar parâmetros para a tabela Clientes
                        command.Parameters.AddWithValue("@IdCliente", txtid.Text);
                        command.Parameters.AddWithValue("@NomeCliente", txtnome.Text);
                        command.Parameters.AddWithValue("@EmailCliente", txtemail.Text);
                        command.Parameters.AddWithValue("@TelefoneCliente", txttel.Text);


                        // Executar a query
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Entrada registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            DialogResult resultado = MessageBox.Show("Pretende realizar reserva?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (resultado == DialogResult.Yes)
                            {
                                NovaReserva novaReserva = new NovaReserva();
                                this.Hide();
                                novaReserva.Show();
                            }
                            else
                            {
                                Clientes clientes = new Clientes();
                                this.Hide();
                                clientes.Show();
                            }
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
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void NovoCliente_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
