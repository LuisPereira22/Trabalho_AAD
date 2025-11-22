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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using GestaoEstacionamento.classes;

namespace GestaoEstacionamento
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (campos_obrigatorios())
            {
                bool loginValido = false;
                string query = @"SELECT COUNT(*) FROM Utilizador WHERE email = @Email AND senha = @Senha;";

                try
                {
                    using (SqlConnection connection = new SqlConnection(Global.connectionString))
                    {
                        connection.Open();

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Adicionar os parâmetros da query
                            command.Parameters.AddWithValue("@Email", txtemail.Text);
                            command.Parameters.AddWithValue("@Senha", txtsenha.Text);

                            // Executar a query e verificar o resultado
                            int count = Convert.ToInt32(command.ExecuteScalar());
                            loginValido = count > 0; // Login válido se o resultado for maior que 0
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao verificar login: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                if (loginValido)
                {
                    MessageBox.Show("Login realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Vagas vagas = new Vagas();
                    this.Hide();
                    vagas.Show();
                }
                else
                {
                    MessageBox.Show("Email ou senha inválidos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        
        }
        

        private bool campos_obrigatorios()
        {
            if (txtemail.Text == "")
            {
                MessageBox.Show("Dado de preenchimento obrigatório!", "ID");
                txtemail.Focus();
                return false;
            }
            if (txtsenha.Text == "")
            {
                MessageBox.Show("Dado de preenchimento obrigatório!", "Nome");
                txtsenha.Focus();
                return false;
            }
            return true;
        }
    }
}
