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
    public partial class EditarCliente : Form
    {
        public EditarCliente(string nome, string email, string telefone)
        {
            InitializeComponent();

            txtnome.Text = nome;
            txtemail.Text = email;
            txttelefone.Text = telefone;
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Clientes clientes = new Clientes();
            this.Hide();
            clientes.Show();
        }


        private void btneditar_Click(object sender, EventArgs e)
        {
            try
            {
                // Obter os valores antigos das TextBox
                string nomeAntigo = txtnome.Text;
                string emailAntigo = txtemail.Text;
                string telefoneAntigo = txttelefone.Text;

                // Obter os novos valores das novas TextBox
                string nomeNovo = txtnovonome.Text;
                string emailNovo = txtnovoemail.Text;
                string telefoneNovo = txtnovotelefone.Text;

                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE Clientes
                             SET nome = @NomeNovo, email = @EmailNovo, telefone = @TelefoneNovo
                             WHERE nome = @NomeAntigo AND email = @EmailAntigo AND telefone = @TelefoneAntigo";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NomeNovo", nomeNovo);
                        command.Parameters.AddWithValue("@EmailNovo", emailNovo);
                        command.Parameters.AddWithValue("@TelefoneNovo", telefoneNovo);

                        command.Parameters.AddWithValue("@NomeAntigo", nomeAntigo);
                        command.Parameters.AddWithValue("@EmailAntigo", emailAntigo);
                        command.Parameters.AddWithValue("@TelefoneAntigo", telefoneAntigo);

                        // Executa o comando
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Dados atualizados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Nenhum registro encontrado com os dados fornecidos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar os dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Clientes clientes = new Clientes();
            this.Hide();
            clientes.Show();
        }

        private void EditarCliente_Load(object sender, EventArgs e)
        {

        }
    }
}
