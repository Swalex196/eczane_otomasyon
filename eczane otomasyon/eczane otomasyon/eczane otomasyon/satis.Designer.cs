namespace eczane_otomasyon
{
    partial class satis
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnKredi = new System.Windows.Forms.Button();
            this.btnNakit = new System.Windows.Forms.Button();
            this.btnToplamTutar = new System.Windows.Forms.Button();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(-3, -1);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(803, 349);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnKredi
            // 
            this.btnKredi.Location = new System.Drawing.Point(94, 354);
            this.btnKredi.Name = "btnKredi";
            this.btnKredi.Size = new System.Drawing.Size(149, 84);
            this.btnKredi.TabIndex = 1;
            this.btnKredi.Text = "kredi kartı";
            this.btnKredi.UseVisualStyleBackColor = true;
            this.btnKredi.Click += new System.EventHandler(this.button_Kredi_Click);
            // 
            // btnNakit
            // 
            this.btnNakit.Location = new System.Drawing.Point(304, 354);
            this.btnNakit.Name = "btnNakit";
            this.btnNakit.Size = new System.Drawing.Size(143, 84);
            this.btnNakit.TabIndex = 1;
            this.btnNakit.Text = "nakit";
            this.btnNakit.UseVisualStyleBackColor = true;
            this.btnNakit.Click += new System.EventHandler(this.button_Nakit_Click);
            // 
            // btnToplamTutar
            // 
            this.btnToplamTutar.Location = new System.Drawing.Point(542, 354);
            this.btnToplamTutar.Name = "btnToplamTutar";
            this.btnToplamTutar.Size = new System.Drawing.Size(143, 34);
            this.btnToplamTutar.TabIndex = 1;
            this.btnToplamTutar.Text = "toplam tutar";
            this.btnToplamTutar.UseVisualStyleBackColor = true;
            this.btnToplamTutar.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtSonuc
            // 
            this.txtSonuc.Location = new System.Drawing.Point(542, 416);
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.Size = new System.Drawing.Size(143, 22);
            this.txtSonuc.TabIndex = 2;
            // 
            // satis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtSonuc);
            this.Controls.Add(this.btnToplamTutar);
            this.Controls.Add(this.btnNakit);
            this.Controls.Add(this.btnKredi);
            this.Controls.Add(this.dataGridView1);
            this.Name = "satis";
            this.Text = "satis";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnKredi;
        private System.Windows.Forms.Button btnNakit;
        private System.Windows.Forms.Button btnToplamTutar;
        private System.Windows.Forms.TextBox txtSonuc;
    }
}