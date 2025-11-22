namespace GestaoEstacionamento
{
    partial class Saidas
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
            this.dataGridViewSaidas = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnvoltar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSaidas)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewSaidas
            // 
            this.dataGridViewSaidas.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSaidas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSaidas.Location = new System.Drawing.Point(151, 89);
            this.dataGridViewSaidas.Name = "dataGridViewSaidas";
            this.dataGridViewSaidas.RowHeadersWidth = 51;
            this.dataGridViewSaidas.RowTemplate.Height = 24;
            this.dataGridViewSaidas.Size = new System.Drawing.Size(1049, 424);
            this.dataGridViewSaidas.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(142, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 54);
            this.label1.TabIndex = 1;
            this.label1.Text = "Saídas";
            // 
            // btnvoltar
            // 
            this.btnvoltar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnvoltar.Location = new System.Drawing.Point(151, 535);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(130, 59);
            this.btnvoltar.TabIndex = 2;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = false;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // Saidas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1339, 635);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewSaidas);
            this.Name = "Saidas";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Saidas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSaidas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewSaidas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnvoltar;
    }
}