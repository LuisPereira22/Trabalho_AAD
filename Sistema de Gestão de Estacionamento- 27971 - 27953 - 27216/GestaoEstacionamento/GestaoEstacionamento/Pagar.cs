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
    public partial class Pagar : Form
    {
        public Pagar(string data, string tempo, string custo, string idcliente, string idsaida)
        {
            InitializeComponent();

            txtdatasaida.Text = data;
            txttempo.Text = tempo;
            txtvalor.Text = custo;
            txtidcliente.Text = idcliente;
            txtidsaida.Text = idsaida;
        }

        private void Pagar_Load(object sender, EventArgs e)
        {

        }

        private void Voltar_Click(object sender, EventArgs e)
        {
            Form1 pagamentos = new Form1();
            this.Hide();
            pagamentos.Show();
        }

        private void btnpagar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime dataPagamento = DateTime.Now;
                decimal valor = decimal.Parse(txtvalor.Text);
                int idcliente = int.Parse(txtidcliente.Text);
                int idsaida = int.Parse(txtidsaida.Text);
                int idpagamento = int.Parse(txtidpagamento.Text);

                int idMetodoPagamento = 0;

                if (checkBoxdinheiro.Checked)
                {
                    idMetodoPagamento = 1; 
                }
                else if (checkBoxmb.Checked)
                {
                    idMetodoPagamento = 2; 
                }
                else if (checkBoxtrans.Checked)
                {
                    idMetodoPagamento = 3; 
                }
                else
                {
                    MessageBox.Show("Por favor, selecione um método de pagamento.");
                    return; 
                }


                using (SqlConnection connection = new SqlConnection(Global.connectionString))
                {
                    connection.Open();
                    
                    string sql = "INSERT INTO Pagamento (id_pagamento, data_pagamento, valor, id_cliente, id_entrada_saida, id_metodo_pagamento) VALUES (@idPagamento, @dataPagamento, @valor, @idCliente, @idSaida, @idMetodoPagamento)";
                    string sql1 = "UPDATE Entrada_Saida SET custo_total = 0 WHERE id_entrada_saida = @idEntradaSaida";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@idPagamento", idpagamento);
                        cmd.Parameters.AddWithValue("@dataPagamento", dataPagamento);
                        cmd.Parameters.AddWithValue("@valor", valor);
                        cmd.Parameters.AddWithValue("@idCliente", idcliente);
                        cmd.Parameters.AddWithValue("@idSaida", idsaida);
                        cmd.Parameters.AddWithValue("@idMetodoPagamento", idMetodoPagamento);

                        // Executar o comando
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Pagamento realizado com sucesso!");
                        }
                        else
                        {
                            MessageBox.Show("Erro ao realizar o pagamento.");
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(sql1, connection))
                    {
                        // Adicionar o parâmetro ao comando
                        cmd.Parameters.AddWithValue("@idEntradaSaida", idsaida);

                        // Executar o comando
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}");
            }
            Form1 pagamentos = new Form1();
            this.Hide();
            pagamentos.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtidcliente_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
