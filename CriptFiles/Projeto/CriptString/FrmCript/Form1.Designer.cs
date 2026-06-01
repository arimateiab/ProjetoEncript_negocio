namespace FrmCript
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
            this.WordOriginal = new System.Windows.Forms.RichTextBox();
            this.WordCriptografado = new System.Windows.Forms.RichTextBox();
            this.btnDescriptografar = new System.Windows.Forms.Button();
            this.txtParametro = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // WordOriginal
            // 
            this.WordOriginal.Location = new System.Drawing.Point(3, 29);
            this.WordOriginal.Name = "WordOriginal";
            this.WordOriginal.Size = new System.Drawing.Size(508, 126);
            this.WordOriginal.TabIndex = 0;
            this.WordOriginal.Text = "";
            // 
            // WordCriptografado
            // 
            this.WordCriptografado.Location = new System.Drawing.Point(3, 246);
            this.WordCriptografado.Name = "WordCriptografado";
            this.WordCriptografado.ReadOnly = true;
            this.WordCriptografado.Size = new System.Drawing.Size(508, 169);
            this.WordCriptografado.TabIndex = 0;
            this.WordCriptografado.Text = "";
            // 
            // btnDescriptografar
            // 
            this.btnDescriptografar.Location = new System.Drawing.Point(3, 159);
            this.btnDescriptografar.Name = "btnDescriptografar";
            this.btnDescriptografar.Size = new System.Drawing.Size(204, 81);
            this.btnDescriptografar.TabIndex = 1;
            this.btnDescriptografar.Text = "criptografar";
            this.btnDescriptografar.UseVisualStyleBackColor = true;
            this.btnDescriptografar.Click += new System.EventHandler(this.btnDescriptografar_Click);
            // 
            // txtParametro
            // 
            this.txtParametro.Location = new System.Drawing.Point(3, 3);
            this.txtParametro.Name = "txtParametro";
            this.txtParametro.Size = new System.Drawing.Size(138, 20);
            this.txtParametro.TabIndex = 2;
            this.txtParametro.Text = "padrao";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(148, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Parâmetro de configuração";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(316, 420);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(195, 78);
            this.button1.TabIndex = 4;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 509);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtParametro);
            this.Controls.Add(this.btnDescriptografar);
            this.Controls.Add(this.WordCriptografado);
            this.Controls.Add(this.WordOriginal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox WordOriginal;
        private System.Windows.Forms.RichTextBox WordCriptografado;
        private System.Windows.Forms.Button btnDescriptografar;
        private System.Windows.Forms.TextBox txtParametro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}

