namespace GestaoEstacionamento
{
    partial class Clientes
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
            this.btnsair = new System.Windows.Forms.Button();
            this.btnreservas = new System.Windows.Forms.Button();
            this.btnpagamentos = new System.Windows.Forms.Button();
            this.btnentradasesaidas = new System.Windows.Forms.Button();
            this.dataGridViewClientes = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnregistar = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRem = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClientes)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnsair);
            this.panel1.Controls.Add(this.btnreservas);
            this.panel1.Controls.Add(this.btnpagamentos);
            this.panel1.Location = new System.Drawing.Point(-1, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(226, 660);
            this.panel1.TabIndex = 0;
            // 
            // btnsair
            // 
            this.btnsair.Location = new System.Drawing.Point(0, 528);
            this.btnsair.Name = "btnsair";
            this.btnsair.Size = new System.Drawing.Size(226, 132);
            this.btnsair.TabIndex = 4;
            this.btnsair.Text = "Sair";
            this.btnsair.UseVisualStyleBackColor = true;
            this.btnsair.Click += new System.EventHandler(this.btnsair_Click);
            // 
            // btnreservas
            // 
            this.btnreservas.Location = new System.Drawing.Point(-3, 162);
            this.btnreservas.Name = "btnreservas";
            this.btnreservas.Size = new System.Drawing.Size(226, 186);
            this.btnreservas.TabIndex = 3;
            this.btnreservas.Text = "Reservas";
            this.btnreservas.UseVisualStyleBackColor = true;
            this.btnreservas.Click += new System.EventHandler(this.btnreservas_Click);
            // 
            // btnpagamentos
            // 
            this.btnpagamentos.Location = new System.Drawing.Point(-3, 348);
            this.btnpagamentos.Name = "btnpagamentos";
            this.btnpagamentos.Size = new System.Drawing.Size(226, 179);
            this.btnpagamentos.TabIndex = 2;
            this.btnpagamentos.Text = "Pagamentos";
            this.btnpagamentos.UseVisualStyleBackColor = true;
            this.btnpagamentos.Click += new System.EventHandler(this.btnpagamentos_Click);
            // 
            // btnentradasesaidas
            // 
            this.btnentradasesaidas.Location = new System.Drawing.Point(-3, -3);
            this.btnentradasesaidas.Name = "btnentradasesaidas";
            this.btnentradasesaidas.Size = new System.Drawing.Size(226, 172);
            this.btnentradasesaidas.TabIndex = 1;
            this.btnentradasesaidas.Text = "Entradas e Saídas";
            this.btnentradasesaidas.UseVisualStyleBackColor = true;
            this.btnentradasesaidas.Click += new System.EventHandler(this.btnentradasesaidas_Click);
            // 
            // dataGridViewClientes
            // 
            this.dataGridViewClientes.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClientes.Location = new System.Drawing.Point(378, 104);
            this.dataGridViewClientes.Name = "dataGridViewClientes";
            this.dataGridViewClientes.RowHeadersWidth = 51;
            this.dataGridViewClientes.RowTemplate.Height = 24;
            this.dataGridViewClientes.Size = new System.Drawing.Size(871, 385);
            this.dataGridViewClientes.TabIndex = 2;
            this.dataGridViewClientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewClientes_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(369, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 54);
            this.label1.TabIndex = 3;
            this.label1.Text = "Clientes";
            // 
            // btnregistar
            // 
            this.btnregistar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnregistar.Location = new System.Drawing.Point(378, 511);
            this.btnregistar.Name = "btnregistar";
            this.btnregistar.Size = new System.Drawing.Size(143, 63);
            this.btnregistar.TabIndex = 4;
            this.btnregistar.Text = "Registar Novo Cliente";
            this.btnregistar.UseVisualStyleBackColor = false;
            this.btnregistar.Click += new System.EventHandler(this.btnregistar_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnEdit.Location = new System.Drawing.Point(721, 511);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(143, 63);
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Text = "Editar Cliente";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnRem
            // 
            this.btnRem.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnRem.Location = new System.Drawing.Point(543, 511);
            this.btnRem.Name = "btnRem";
            this.btnRem.Size = new System.Drawing.Size(143, 63);
            this.btnRem.TabIndex = 7;
            this.btnRem.Text = "Remover Cliente";
            this.btnRem.UseVisualStyleBackColor = false;
            this.btnRem.Click += new System.EventHandler(this.button4_Click);
            // 
            // Clientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1379, 662);
            this.Controls.Add(this.btnRem);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnregistar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewClientes);
            this.Controls.Add(this.btnentradasesaidas);
            this.Controls.Add(this.panel1);
            this.Name = "Clientes";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Clientes_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnentradasesaidas;
        private System.Windows.Forms.Button btnpagamentos;
        private System.Windows.Forms.Button btnreservas;
        private System.Windows.Forms.Button btnsair;
        private System.Windows.Forms.DataGridView dataGridViewClientes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnregistar;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRem;
    }
}