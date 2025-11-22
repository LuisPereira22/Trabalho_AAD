namespace GestaoEstacionamento
{
    partial class Vagas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.btnsair = new System.Windows.Forms.Button();
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnformpagamentos = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnformreservas = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnformclientes = new System.Windows.Forms.Button();
            this.dataGridViewEntradas = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnaddentrada = new System.Windows.Forms.Button();
            this.btnregsaida = new System.Windows.Forms.Button();
            this.btnprocuveiculo = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEntradas)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Location = new System.Drawing.Point(-1, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(226, 660);
            this.panel1.TabIndex = 0;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.btnsair);
            this.panel7.Controls.Add(this.panel8);
            this.panel7.Location = new System.Drawing.Point(3, 528);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(223, 129);
            this.panel7.TabIndex = 4;
            // 
            // btnsair
            // 
            this.btnsair.Location = new System.Drawing.Point(-3, 0);
            this.btnsair.Name = "btnsair";
            this.btnsair.Size = new System.Drawing.Size(226, 132);
            this.btnsair.TabIndex = 4;
            this.btnsair.Text = "Sair";
            this.btnsair.UseVisualStyleBackColor = true;
            this.btnsair.Click += new System.EventHandler(this.button4_Click);
            // 
            // panel8
            // 
            this.panel8.Location = new System.Drawing.Point(0, 165);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(210, 169);
            this.panel8.TabIndex = 2;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btnformpagamentos);
            this.panel5.Controls.Add(this.panel6);
            this.panel5.Location = new System.Drawing.Point(3, 353);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(223, 169);
            this.panel5.TabIndex = 3;
            // 
            // btnformpagamentos
            // 
            this.btnformpagamentos.Location = new System.Drawing.Point(-3, 0);
            this.btnformpagamentos.Name = "btnformpagamentos";
            this.btnformpagamentos.Size = new System.Drawing.Size(226, 179);
            this.btnformpagamentos.TabIndex = 3;
            this.btnformpagamentos.Text = "Pagamentos";
            this.btnformpagamentos.UseVisualStyleBackColor = true;
            this.btnformpagamentos.Click += new System.EventHandler(this.btnformpagamentos_Click);
            // 
            // panel6
            // 
            this.panel6.Location = new System.Drawing.Point(0, 165);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(210, 169);
            this.panel6.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnformreservas);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(3, 178);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(223, 169);
            this.panel2.TabIndex = 1;
            // 
            // btnformreservas
            // 
            this.btnformreservas.Location = new System.Drawing.Point(-3, -6);
            this.btnformreservas.Name = "btnformreservas";
            this.btnformreservas.Size = new System.Drawing.Size(226, 179);
            this.btnformreservas.TabIndex = 2;
            this.btnformreservas.Text = "Reservas";
            this.btnformreservas.UseVisualStyleBackColor = true;
            this.btnformreservas.Click += new System.EventHandler(this.btnformreservas_Click);
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(0, 165);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(210, 169);
            this.panel3.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btnformclientes);
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(223, 169);
            this.panel4.TabIndex = 2;
            // 
            // btnformclientes
            // 
            this.btnformclientes.Location = new System.Drawing.Point(-3, -3);
            this.btnformclientes.Name = "btnformclientes";
            this.btnformclientes.Size = new System.Drawing.Size(226, 172);
            this.btnformclientes.TabIndex = 1;
            this.btnformclientes.Text = "Clientes";
            this.btnformclientes.UseVisualStyleBackColor = true;
            this.btnformclientes.Click += new System.EventHandler(this.btnformclientes_Click);
            // 
            // dataGridViewEntradas
            // 
            this.dataGridViewEntradas.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewEntradas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEntradas.Location = new System.Drawing.Point(281, 81);
            this.dataGridViewEntradas.Name = "dataGridViewEntradas";
            this.dataGridViewEntradas.RowHeadersWidth = 51;
            this.dataGridViewEntradas.RowTemplate.Height = 24;
            this.dataGridViewEntradas.Size = new System.Drawing.Size(1049, 424);
            this.dataGridViewEntradas.TabIndex = 1;
            this.dataGridViewEntradas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewEntradas_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(272, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 54);
            this.label1.TabIndex = 2;
            this.label1.Text = "Entradas";
            // 
            // btnaddentrada
            // 
            this.btnaddentrada.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnaddentrada.Location = new System.Drawing.Point(281, 531);
            this.btnaddentrada.Name = "btnaddentrada";
            this.btnaddentrada.Size = new System.Drawing.Size(124, 64);
            this.btnaddentrada.TabIndex = 3;
            this.btnaddentrada.Text = "Adicionar Entrada";
            this.btnaddentrada.UseVisualStyleBackColor = false;
            this.btnaddentrada.Click += new System.EventHandler(this.btnaddentrada_Click);
            // 
            // btnregsaida
            // 
            this.btnregsaida.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnregsaida.Location = new System.Drawing.Point(440, 531);
            this.btnregsaida.Name = "btnregsaida";
            this.btnregsaida.Size = new System.Drawing.Size(124, 64);
            this.btnregsaida.TabIndex = 4;
            this.btnregsaida.Text = "Registar Saída";
            this.btnregsaida.UseVisualStyleBackColor = false;
            this.btnregsaida.Click += new System.EventHandler(this.btnregsaida_Click);
            // 
            // btnprocuveiculo
            // 
            this.btnprocuveiculo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnprocuveiculo.Location = new System.Drawing.Point(598, 531);
            this.btnprocuveiculo.Name = "btnprocuveiculo";
            this.btnprocuveiculo.Size = new System.Drawing.Size(124, 64);
            this.btnprocuveiculo.TabIndex = 5;
            this.btnprocuveiculo.Text = "Ver Saídas";
            this.btnprocuveiculo.UseVisualStyleBackColor = false;
            this.btnprocuveiculo.Click += new System.EventHandler(this.btnprocuveiculo_Click);
            // 
            // Vagas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1379, 662);
            this.Controls.Add(this.btnprocuveiculo);
            this.Controls.Add(this.btnregsaida);
            this.Controls.Add(this.btnaddentrada);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewEntradas);
            this.Controls.Add(this.panel1);
            this.Name = "Vagas";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Vagas_Load);
            this.panel1.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEntradas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button btnsair;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button btnformpagamentos;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnformreservas;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnformclientes;
        private System.Windows.Forms.DataGridView dataGridViewEntradas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnaddentrada;
        private System.Windows.Forms.Button btnregsaida;
        private System.Windows.Forms.Button btnprocuveiculo;
    }
}