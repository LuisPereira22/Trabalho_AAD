namespace GestaoEstacionamento
{
    partial class Form1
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
            this.btnentradassaidas = new System.Windows.Forms.Button();
            this.btnreservas = new System.Windows.Forms.Button();
            this.btnclientes = new System.Windows.Forms.Button();
            this.btnsair = new System.Windows.Forms.Button();
            this.dataGridViewporpagar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnpagar = new System.Windows.Forms.Button();
            this.btnverpagamentos = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewporpagar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnsair);
            this.panel1.Controls.Add(this.btnreservas);
            this.panel1.Controls.Add(this.btnclientes);
            this.panel1.Controls.Add(this.btnentradassaidas);
            this.panel1.Location = new System.Drawing.Point(1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(231, 662);
            this.panel1.TabIndex = 0;
            // 
            // btnentradassaidas
            // 
            this.btnentradassaidas.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnentradassaidas.Location = new System.Drawing.Point(3, 178);
            this.btnentradassaidas.Name = "btnentradassaidas";
            this.btnentradassaidas.Size = new System.Drawing.Size(226, 172);
            this.btnentradassaidas.TabIndex = 1;
            this.btnentradassaidas.Text = "Entradas e Saídas";
            this.btnentradassaidas.UseVisualStyleBackColor = false;
            this.btnentradassaidas.Click += new System.EventHandler(this.btnentradassaidas_Click);
            // 
            // btnreservas
            // 
            this.btnreservas.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnreservas.Location = new System.Drawing.Point(2, 356);
            this.btnreservas.Name = "btnreservas";
            this.btnreservas.Size = new System.Drawing.Size(226, 172);
            this.btnreservas.TabIndex = 2;
            this.btnreservas.Text = "Reservas";
            this.btnreservas.UseVisualStyleBackColor = false;
            this.btnreservas.Click += new System.EventHandler(this.btnreservas_Click);
            // 
            // btnclientes
            // 
            this.btnclientes.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnclientes.Location = new System.Drawing.Point(3, 0);
            this.btnclientes.Name = "btnclientes";
            this.btnclientes.Size = new System.Drawing.Size(226, 172);
            this.btnclientes.TabIndex = 3;
            this.btnclientes.Text = "Clientes";
            this.btnclientes.UseVisualStyleBackColor = false;
            this.btnclientes.Click += new System.EventHandler(this.btnclientes_Click);
            // 
            // btnsair
            // 
            this.btnsair.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnsair.Location = new System.Drawing.Point(2, 534);
            this.btnsair.Name = "btnsair";
            this.btnsair.Size = new System.Drawing.Size(225, 116);
            this.btnsair.TabIndex = 1;
            this.btnsair.Text = "Sair";
            this.btnsair.UseVisualStyleBackColor = false;
            this.btnsair.Click += new System.EventHandler(this.btnsair_Click);
            // 
            // dataGridViewporpagar
            // 
            this.dataGridViewporpagar.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewporpagar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewporpagar.Location = new System.Drawing.Point(281, 81);
            this.dataGridViewporpagar.Name = "dataGridViewporpagar";
            this.dataGridViewporpagar.RowHeadersWidth = 51;
            this.dataGridViewporpagar.RowTemplate.Height = 24;
            this.dataGridViewporpagar.Size = new System.Drawing.Size(1049, 424);
            this.dataGridViewporpagar.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(272, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 54);
            this.label1.TabIndex = 2;
            this.label1.Text = "Por Pagar";
            // 
            // btnpagar
            // 
            this.btnpagar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnpagar.Location = new System.Drawing.Point(281, 534);
            this.btnpagar.Name = "btnpagar";
            this.btnpagar.Size = new System.Drawing.Size(152, 69);
            this.btnpagar.TabIndex = 3;
            this.btnpagar.Text = "Pagar";
            this.btnpagar.UseVisualStyleBackColor = false;
            this.btnpagar.Click += new System.EventHandler(this.btnpagar_Click);
            // 
            // btnverpagamentos
            // 
            this.btnverpagamentos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnverpagamentos.Location = new System.Drawing.Point(486, 534);
            this.btnverpagamentos.Name = "btnverpagamentos";
            this.btnverpagamentos.Size = new System.Drawing.Size(152, 69);
            this.btnverpagamentos.TabIndex = 4;
            this.btnverpagamentos.Text = "Ver Pagamentos";
            this.btnverpagamentos.UseVisualStyleBackColor = false;
            this.btnverpagamentos.Click += new System.EventHandler(this.btnverpagamentos_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1379, 662);
            this.Controls.Add(this.btnverpagamentos);
            this.Controls.Add(this.btnpagar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewporpagar);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewporpagar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnentradassaidas;
        private System.Windows.Forms.Button btnsair;
        private System.Windows.Forms.Button btnreservas;
        private System.Windows.Forms.Button btnclientes;
        private System.Windows.Forms.DataGridView dataGridViewporpagar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnpagar;
        private System.Windows.Forms.Button btnverpagamentos;
    }
}