namespace Temperatura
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.txbTemperatura = new System.Windows.Forms.TextBox();
            this.btnVerificarClima = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.pibTemperatura = new System.Windows.Forms.PictureBox();
            this.ptbIcone = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pibTemperatura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbIcone)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(101, 34);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(242, 24);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Medidor de Temperatura";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Location = new System.Drawing.Point(79, 98);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(109, 13);
            this.lblTemperatura.TabIndex = 2;
            this.lblTemperatura.Text = "Digite a Temperatura:";
            // 
            // txbTemperatura
            // 
            this.txbTemperatura.Location = new System.Drawing.Point(194, 95);
            this.txbTemperatura.Name = "txbTemperatura";
            this.txbTemperatura.Size = new System.Drawing.Size(100, 20);
            this.txbTemperatura.TabIndex = 3;
            // 
            // btnVerificarClima
            // 
            this.btnVerificarClima.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerificarClima.Location = new System.Drawing.Point(180, 121);
            this.btnVerificarClima.Name = "btnVerificarClima";
            this.btnVerificarClima.Size = new System.Drawing.Size(137, 53);
            this.btnVerificarClima.TabIndex = 4;
            this.btnVerificarClima.Text = "Verificar Clima";
            this.btnVerificarClima.UseVisualStyleBackColor = true;
            this.btnVerificarClima.Click += new System.EventHandler(this.btnVerificarClima_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(105, 312);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 13);
            this.lblResultado.TabIndex = 6;
            // 
            // pibTemperatura
            // 
            this.pibTemperatura.Location = new System.Drawing.Point(180, 180);
            this.pibTemperatura.Name = "pibTemperatura";
            this.pibTemperatura.Size = new System.Drawing.Size(136, 116);
            this.pibTemperatura.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pibTemperatura.TabIndex = 5;
            this.pibTemperatura.TabStop = false;
            // 
            // ptbIcone
            // 
            this.ptbIcone.Image = global::Temperatura.Properties.Resources.logoTemperatura_png;
            this.ptbIcone.Location = new System.Drawing.Point(366, 12);
            this.ptbIcone.Name = "ptbIcone";
            this.ptbIcone.Size = new System.Drawing.Size(100, 80);
            this.ptbIcone.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ptbIcone.TabIndex = 1;
            this.ptbIcone.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 383);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.pibTemperatura);
            this.Controls.Add(this.btnVerificarClima);
            this.Controls.Add(this.txbTemperatura);
            this.Controls.Add(this.lblTemperatura);
            this.Controls.Add(this.ptbIcone);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Form1";
            this.Text = "Temperatura";
            ((System.ComponentModel.ISupportInitialize)(this.pibTemperatura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbIcone)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.PictureBox ptbIcone;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.TextBox txbTemperatura;
        private System.Windows.Forms.Button btnVerificarClima;
        private System.Windows.Forms.PictureBox pibTemperatura;
        private System.Windows.Forms.Label lblResultado;
    }
}

