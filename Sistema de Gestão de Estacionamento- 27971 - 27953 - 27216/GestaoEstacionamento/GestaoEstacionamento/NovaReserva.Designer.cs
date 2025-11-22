namespace GestaoEstacionamento
{
    partial class NovaReserva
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
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.btnInserir = new System.Windows.Forms.Button();
            this.txtIdRes = new System.Windows.Forms.TextBox();
            this.lbl5 = new System.Windows.Forms.Label();
            this.lbl6 = new System.Windows.Forms.Label();
            this.txtIdCln = new System.Windows.Forms.TextBox();
            this.txtIdVcl = new System.Windows.Forms.TextBox();
            this.lbl7 = new System.Windows.Forms.Label();
            this.txtIdVaga = new System.Windows.Forms.TextBox();
            this.lbl8 = new System.Windows.Forms.Label();
            this.txtIdTrf = new System.Windows.Forms.TextBox();
            this.dateTimePickerentrada = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickersaida = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lbl1.Location = new System.Drawing.Point(521, 47);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(281, 54);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "Nova Reserva";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.Location = new System.Drawing.Point(151, 159);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(123, 31);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "Id Reserva";
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.Location = new System.Drawing.Point(917, 159);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(152, 31);
            this.lbl3.TabIndex = 2;
            this.lbl3.Text = "Data Entrada";
            // 
            // lbl4
            // 
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.Location = new System.Drawing.Point(917, 229);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(128, 31);
            this.lbl4.TabIndex = 3;
            this.lbl4.Text = "Data Saída";
            // 
            // btnvoltar
            // 
            this.btnvoltar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnvoltar.Location = new System.Drawing.Point(48, 494);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(162, 68);
            this.btnvoltar.TabIndex = 4;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = false;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // btnInserir
            // 
            this.btnInserir.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnInserir.Location = new System.Drawing.Point(575, 451);
            this.btnInserir.Name = "btnInserir";
            this.btnInserir.Size = new System.Drawing.Size(162, 68);
            this.btnInserir.TabIndex = 5;
            this.btnInserir.Text = "Inserir";
            this.btnInserir.UseVisualStyleBackColor = false;
            this.btnInserir.Click += new System.EventHandler(this.btnInserir_Click);
            // 
            // txtIdRes
            // 
            this.txtIdRes.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtIdRes.Location = new System.Drawing.Point(306, 162);
            this.txtIdRes.Multiline = true;
            this.txtIdRes.Name = "txtIdRes";
            this.txtIdRes.Size = new System.Drawing.Size(170, 28);
            this.txtIdRes.TabIndex = 7;
            // 
            // lbl5
            // 
            this.lbl5.AutoSize = true;
            this.lbl5.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.Location = new System.Drawing.Point(151, 238);
            this.lbl5.Name = "lbl5";
            this.lbl5.Size = new System.Drawing.Size(116, 31);
            this.lbl5.TabIndex = 9;
            this.lbl5.Text = "Id Cliente";
            // 
            // lbl6
            // 
            this.lbl6.AutoSize = true;
            this.lbl6.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.Location = new System.Drawing.Point(151, 315);
            this.lbl6.Name = "lbl6";
            this.lbl6.Size = new System.Drawing.Size(120, 31);
            this.lbl6.TabIndex = 10;
            this.lbl6.Text = "Id Veículo";
            // 
            // txtIdCln
            // 
            this.txtIdCln.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtIdCln.Location = new System.Drawing.Point(306, 238);
            this.txtIdCln.Multiline = true;
            this.txtIdCln.Name = "txtIdCln";
            this.txtIdCln.Size = new System.Drawing.Size(170, 28);
            this.txtIdCln.TabIndex = 11;
            // 
            // txtIdVcl
            // 
            this.txtIdVcl.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtIdVcl.Location = new System.Drawing.Point(306, 315);
            this.txtIdVcl.Multiline = true;
            this.txtIdVcl.Name = "txtIdVcl";
            this.txtIdVcl.Size = new System.Drawing.Size(170, 28);
            this.txtIdVcl.TabIndex = 12;
            // 
            // lbl7
            // 
            this.lbl7.AutoSize = true;
            this.lbl7.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl7.Location = new System.Drawing.Point(544, 159);
            this.lbl7.Name = "lbl7";
            this.lbl7.Size = new System.Drawing.Size(92, 31);
            this.lbl7.TabIndex = 13;
            this.lbl7.Text = "Id Vaga";
            // 
            // txtIdVaga
            // 
            this.txtIdVaga.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtIdVaga.Location = new System.Drawing.Point(676, 162);
            this.txtIdVaga.Multiline = true;
            this.txtIdVaga.Name = "txtIdVaga";
            this.txtIdVaga.Size = new System.Drawing.Size(170, 28);
            this.txtIdVaga.TabIndex = 14;
            // 
            // lbl8
            // 
            this.lbl8.AutoSize = true;
            this.lbl8.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl8.Location = new System.Drawing.Point(544, 229);
            this.lbl8.Name = "lbl8";
            this.lbl8.Size = new System.Drawing.Size(101, 31);
            this.lbl8.TabIndex = 15;
            this.lbl8.Text = "Id Tarifa";
            // 
            // txtIdTrf
            // 
            this.txtIdTrf.ForeColor = System.Drawing.SystemColors.MenuText;
            this.txtIdTrf.Location = new System.Drawing.Point(676, 232);
            this.txtIdTrf.Multiline = true;
            this.txtIdTrf.Name = "txtIdTrf";
            this.txtIdTrf.Size = new System.Drawing.Size(170, 28);
            this.txtIdTrf.TabIndex = 16;
            // 
            // dateTimePickerentrada
            // 
            this.dateTimePickerentrada.Location = new System.Drawing.Point(1092, 166);
            this.dateTimePickerentrada.Name = "dateTimePickerentrada";
            this.dateTimePickerentrada.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerentrada.TabIndex = 17;
            // 
            // dateTimePickersaida
            // 
            this.dateTimePickersaida.Location = new System.Drawing.Point(1092, 236);
            this.dateTimePickersaida.Name = "dateTimePickersaida";
            this.dateTimePickersaida.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickersaida.TabIndex = 18;
            // 
            // NovaReserva
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1339, 635);
            this.Controls.Add(this.dateTimePickersaida);
            this.Controls.Add(this.dateTimePickerentrada);
            this.Controls.Add(this.txtIdTrf);
            this.Controls.Add(this.lbl8);
            this.Controls.Add(this.txtIdVaga);
            this.Controls.Add(this.lbl7);
            this.Controls.Add(this.txtIdVcl);
            this.Controls.Add(this.txtIdCln);
            this.Controls.Add(this.lbl6);
            this.Controls.Add(this.lbl5);
            this.Controls.Add(this.txtIdRes);
            this.Controls.Add(this.btnInserir);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl1);
            this.Name = "NovaReserva";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NovaReserva";
            this.Load += new System.EventHandler(this.NovaReserva_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.Button btnInserir;
        private System.Windows.Forms.TextBox txtIdRes;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.TextBox txtIdCln;
        private System.Windows.Forms.TextBox txtIdVcl;
        private System.Windows.Forms.Label lbl7;
        private System.Windows.Forms.TextBox txtIdVaga;
        private System.Windows.Forms.Label lbl8;
        private System.Windows.Forms.TextBox txtIdTrf;
        private System.Windows.Forms.DateTimePicker dateTimePickerentrada;
        private System.Windows.Forms.DateTimePicker dateTimePickersaida;
    }
}