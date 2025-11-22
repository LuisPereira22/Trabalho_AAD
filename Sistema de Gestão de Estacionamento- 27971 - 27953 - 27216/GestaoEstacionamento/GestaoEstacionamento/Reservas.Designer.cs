namespace GestaoEstacionamento
{
    partial class ConsultaReservas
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.dataGridViewReservas = new System.Windows.Forms.DataGridView();
            this.btnFormclientes = new System.Windows.Forms.Button();
            this.btnFormvagas = new System.Windows.Forms.Button();
            this.btnFormpagamentos = new System.Windows.Forms.Button();
            this.btnAddentrada = new System.Windows.Forms.Button();
            this.btnRmvreserva = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnResvoltar = new System.Windows.Forms.Button();
            this.btnAtzreserva = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReservas)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(272, 24);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(189, 54);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Reservas";
            // 
            // btnvoltar
            // 
            this.btnvoltar.Location = new System.Drawing.Point(0, 0);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(75, 23);
            this.btnvoltar.TabIndex = 10;
            // 
            // dataGridViewReservas
            // 
            this.dataGridViewReservas.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReservas.Location = new System.Drawing.Point(281, 81);
            this.dataGridViewReservas.Name = "dataGridViewReservas";
            this.dataGridViewReservas.RowHeadersWidth = 51;
            this.dataGridViewReservas.RowTemplate.Height = 24;
            this.dataGridViewReservas.Size = new System.Drawing.Size(1049, 424);
            this.dataGridViewReservas.TabIndex = 2;
            this.dataGridViewReservas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewEntradas_CellContentClick);
            // 
            // btnFormclientes
            // 
            this.btnFormclientes.Location = new System.Drawing.Point(14, 12);
            this.btnFormclientes.Name = "btnFormclientes";
            this.btnFormclientes.Size = new System.Drawing.Size(210, 161);
            this.btnFormclientes.TabIndex = 6;
            this.btnFormclientes.Text = "Clientes";
            this.btnFormclientes.UseVisualStyleBackColor = true;
            this.btnFormclientes.Click += new System.EventHandler(this.btnFormclientes_Click);
            // 
            // btnFormvagas
            // 
            this.btnFormvagas.Location = new System.Drawing.Point(14, 179);
            this.btnFormvagas.Name = "btnFormvagas";
            this.btnFormvagas.Size = new System.Drawing.Size(210, 161);
            this.btnFormvagas.TabIndex = 7;
            this.btnFormvagas.Text = "Entradas e Saídas";
            this.btnFormvagas.UseVisualStyleBackColor = true;
            this.btnFormvagas.Click += new System.EventHandler(this.btnFormvagas_Click);
            // 
            // btnFormpagamentos
            // 
            this.btnFormpagamentos.Location = new System.Drawing.Point(14, 346);
            this.btnFormpagamentos.Name = "btnFormpagamentos";
            this.btnFormpagamentos.Size = new System.Drawing.Size(210, 161);
            this.btnFormpagamentos.TabIndex = 8;
            this.btnFormpagamentos.Text = "Pagamentos";
            this.btnFormpagamentos.UseVisualStyleBackColor = true;
            this.btnFormpagamentos.Click += new System.EventHandler(this.btnFormpagamentos_Click);
            // 
            // btnAddentrada
            // 
            this.btnAddentrada.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnAddentrada.Location = new System.Drawing.Point(281, 537);
            this.btnAddentrada.Name = "btnAddentrada";
            this.btnAddentrada.Size = new System.Drawing.Size(132, 64);
            this.btnAddentrada.TabIndex = 3;
            this.btnAddentrada.Text = "Adicionar Reserva";
            this.btnAddentrada.UseVisualStyleBackColor = false;
            this.btnAddentrada.Click += new System.EventHandler(this.btnAddentrada_Click);
            // 
            // btnRmvreserva
            // 
            this.btnRmvreserva.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnRmvreserva.Location = new System.Drawing.Point(599, 537);
            this.btnRmvreserva.Name = "btnRmvreserva";
            this.btnRmvreserva.Size = new System.Drawing.Size(132, 64);
            this.btnRmvreserva.TabIndex = 5;
            this.btnRmvreserva.Text = "Remover Reserva";
            this.btnRmvreserva.UseVisualStyleBackColor = false;
            this.btnRmvreserva.Click += new System.EventHandler(this.btnRmvreserva_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnResvoltar);
            this.panel1.Controls.Add(this.btnFormclientes);
            this.panel1.Controls.Add(this.btnFormvagas);
            this.panel1.Controls.Add(this.btnFormpagamentos);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(243, 662);
            this.panel1.TabIndex = 9;
            // 
            // btnResvoltar
            // 
            this.btnResvoltar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnResvoltar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnResvoltar.Location = new System.Drawing.Point(14, 527);
            this.btnResvoltar.Name = "btnResvoltar";
            this.btnResvoltar.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnResvoltar.Size = new System.Drawing.Size(210, 74);
            this.btnResvoltar.TabIndex = 10;
            this.btnResvoltar.Text = "Sair";
            this.btnResvoltar.UseVisualStyleBackColor = false;
            this.btnResvoltar.Click += new System.EventHandler(this.btnResvoltar_Click);
            // 
            // btnAtzreserva
            // 
            this.btnAtzreserva.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnAtzreserva.Location = new System.Drawing.Point(442, 537);
            this.btnAtzreserva.Name = "btnAtzreserva";
            this.btnAtzreserva.Size = new System.Drawing.Size(128, 64);
            this.btnAtzreserva.TabIndex = 4;
            this.btnAtzreserva.Text = "Atualizar Reserva";
            this.btnAtzreserva.UseVisualStyleBackColor = false;
            this.btnAtzreserva.Click += new System.EventHandler(this.btnAtzreserva_Click);
            // 
            // ConsultaReservas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1379, 662);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnAddentrada);
            this.Controls.Add(this.btnAtzreserva);
            this.Controls.Add(this.btnRmvreserva);
            this.Controls.Add(this.dataGridViewReservas);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.lblTitulo);
            this.Name = "ConsultaReservas";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ConsultaReservas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReservas)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.DataGridView dataGridViewReservas;
        private System.Windows.Forms.Button btnFormclientes;
        private System.Windows.Forms.Button btnFormvagas;
        private System.Windows.Forms.Button btnFormpagamentos;
        private System.Windows.Forms.Button btnAddentrada;
        private System.Windows.Forms.Button btnRmvreserva;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnResvoltar;
        private System.Windows.Forms.Button btnAtzreserva;
    }
}