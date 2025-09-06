namespace APP_CARTELA
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.GbCartela = new System.Windows.Forms.GroupBox();
            this.BtnSortear = new System.Windows.Forms.Button();
            this.QtdAposta = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.RbQuina = new System.Windows.Forms.RadioButton();
            this.RbLotofacil = new System.Windows.Forms.RadioButton();
            this.RbLotomania = new System.Windows.Forms.RadioButton();
            this.RbMegasena = new System.Windows.Forms.RadioButton();
            this.PnCartela = new System.Windows.Forms.Panel();
            this.GbCartela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QtdAposta)).BeginInit();
            this.SuspendLayout();
            // 
            // GbCartela
            // 
            this.GbCartela.BackColor = System.Drawing.Color.Gray;
            this.GbCartela.Controls.Add(this.BtnSortear);
            this.GbCartela.Controls.Add(this.QtdAposta);
            this.GbCartela.Controls.Add(this.label1);
            this.GbCartela.Controls.Add(this.RbQuina);
            this.GbCartela.Controls.Add(this.RbLotofacil);
            this.GbCartela.Controls.Add(this.RbLotomania);
            this.GbCartela.Controls.Add(this.RbMegasena);
            this.GbCartela.Location = new System.Drawing.Point(12, 12);
            this.GbCartela.Name = "GbCartela";
            this.GbCartela.Size = new System.Drawing.Size(909, 186);
            this.GbCartela.TabIndex = 0;
            this.GbCartela.TabStop = false;
            this.GbCartela.Text = "GERAR CARTELA PARA O SEGUINTE JOGO";
            // 
            // BtnSortear
            // 
            this.BtnSortear.BackColor = System.Drawing.Color.Crimson;
            this.BtnSortear.ForeColor = System.Drawing.Color.White;
            this.BtnSortear.Location = new System.Drawing.Point(223, 117);
            this.BtnSortear.Name = "BtnSortear";
            this.BtnSortear.Size = new System.Drawing.Size(617, 42);
            this.BtnSortear.TabIndex = 5;
            this.BtnSortear.Text = "SORTEAR CARTELA";
            this.BtnSortear.UseVisualStyleBackColor = false;
            this.BtnSortear.Click += new System.EventHandler(this.BtnSortear_Click);
            // 
            // QtdAposta
            // 
            this.QtdAposta.Location = new System.Drawing.Point(32, 128);
            this.QtdAposta.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.QtdAposta.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.QtdAposta.Name = "QtdAposta";
            this.QtdAposta.Size = new System.Drawing.Size(134, 26);
            this.QtdAposta.TabIndex = 4;
            this.QtdAposta.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "NUMERO DE APOSTAS:";
            // 
            // RbQuina
            // 
            this.RbQuina.AutoSize = true;
            this.RbQuina.Location = new System.Drawing.Point(760, 57);
            this.RbQuina.Name = "RbQuina";
            this.RbQuina.Size = new System.Drawing.Size(80, 23);
            this.RbQuina.TabIndex = 3;
            this.RbQuina.TabStop = true;
            this.RbQuina.Text = "QUINA";
            this.RbQuina.UseVisualStyleBackColor = true;
            // 
            // RbLotofacil
            // 
            this.RbLotofacil.AutoSize = true;
            this.RbLotofacil.Location = new System.Drawing.Point(502, 57);
            this.RbLotofacil.Name = "RbLotofacil";
            this.RbLotofacil.Size = new System.Drawing.Size(112, 23);
            this.RbLotofacil.TabIndex = 2;
            this.RbLotofacil.TabStop = true;
            this.RbLotofacil.Text = "LOTOFACIL";
            this.RbLotofacil.UseVisualStyleBackColor = true;
            // 
            // RbLotomania
            // 
            this.RbLotomania.AutoSize = true;
            this.RbLotomania.Location = new System.Drawing.Point(264, 57);
            this.RbLotomania.Name = "RbLotomania";
            this.RbLotomania.Size = new System.Drawing.Size(122, 23);
            this.RbLotomania.TabIndex = 1;
            this.RbLotomania.TabStop = true;
            this.RbLotomania.Text = "LOTOMANIA";
            this.RbLotomania.UseVisualStyleBackColor = true;
            // 
            // RbMegasena
            // 
            this.RbMegasena.AutoSize = true;
            this.RbMegasena.Location = new System.Drawing.Point(32, 57);
            this.RbMegasena.Name = "RbMegasena";
            this.RbMegasena.Size = new System.Drawing.Size(114, 23);
            this.RbMegasena.TabIndex = 0;
            this.RbMegasena.TabStop = true;
            this.RbMegasena.Text = "MEGASENA";
            this.RbMegasena.UseVisualStyleBackColor = true;
            // 
            // PnCartela
            // 
            this.PnCartela.BackColor = System.Drawing.Color.Gray;
            this.PnCartela.Location = new System.Drawing.Point(12, 204);
            this.PnCartela.Name = "PnCartela";
            this.PnCartela.Size = new System.Drawing.Size(909, 508);
            this.PnCartela.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(933, 724);
            this.Controls.Add(this.PnCartela);
            this.Controls.Add(this.GbCartela);
            this.Font = new System.Drawing.Font("Palatino Linotype", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "GERADOR DE CARTELA";
            this.GbCartela.ResumeLayout(false);
            this.GbCartela.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QtdAposta)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GbCartela;
        private System.Windows.Forms.RadioButton RbQuina;
        private System.Windows.Forms.RadioButton RbLotofacil;
        private System.Windows.Forms.RadioButton RbLotomania;
        private System.Windows.Forms.RadioButton RbMegasena;
        private System.Windows.Forms.NumericUpDown QtdAposta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnSortear;
        private System.Windows.Forms.Panel PnCartela;
    }
}

