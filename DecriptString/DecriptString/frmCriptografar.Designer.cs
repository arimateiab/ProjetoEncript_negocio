namespace DecriptString
{
    partial class frmCriptografar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCriptografar));
            this.btnCriptografar = new System.Windows.Forms.Button();
            this.richOriginal = new System.Windows.Forms.RichTextBox();
            this.btnColar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnEditParam = new System.Windows.Forms.Button();
            this.txtParametro = new System.Windows.Forms.TextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabControlCriptografar = new System.Windows.Forms.TabControl();
            this.tabCriptografar = new System.Windows.Forms.TabPage();
            this.tabCriptografado = new System.Windows.Forms.TabPage();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnEnviarEmail = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCopiar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.richCriptografado = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabControlCriptografar.SuspendLayout();
            this.tabCriptografar.SuspendLayout();
            this.tabCriptografado.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCriptografar
            // 
            this.btnCriptografar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCriptografar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCriptografar.FlatAppearance.BorderSize = 0;
            this.btnCriptografar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCriptografar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCriptografar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCriptografar.ForeColor = System.Drawing.Color.White;
            this.btnCriptografar.Image = ((System.Drawing.Image)(resources.GetObject("btnCriptografar.Image")));
            this.btnCriptografar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCriptografar.Location = new System.Drawing.Point(23, 80);
            this.btnCriptografar.Name = "btnCriptografar";
            this.btnCriptografar.Size = new System.Drawing.Size(196, 45);
            this.btnCriptografar.TabIndex = 8;
            this.btnCriptografar.Text = "Criptografar";
            this.btnCriptografar.UseVisualStyleBackColor = false;
            this.btnCriptografar.Click += new System.EventHandler(this.btnCriptografar_Click);
            // 
            // richOriginal
            // 
            this.richOriginal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.richOriginal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richOriginal.ForeColor = System.Drawing.Color.Yellow;
            this.richOriginal.Location = new System.Drawing.Point(23, 131);
            this.richOriginal.Name = "richOriginal";
            this.richOriginal.Size = new System.Drawing.Size(901, 429);
            this.richOriginal.TabIndex = 6;
            this.richOriginal.Text = "";
            // 
            // btnColar
            // 
            this.btnColar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnColar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnColar.FlatAppearance.BorderSize = 0;
            this.btnColar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnColar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnColar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnColar.ForeColor = System.Drawing.Color.White;
            this.btnColar.Image = ((System.Drawing.Image)(resources.GetObject("btnColar.Image")));
            this.btnColar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnColar.Location = new System.Drawing.Point(467, 80);
            this.btnColar.Name = "btnColar";
            this.btnColar.Size = new System.Drawing.Size(195, 45);
            this.btnColar.TabIndex = 9;
            this.btnColar.Text = "Colar";
            this.btnColar.UseVisualStyleBackColor = false;
            this.btnColar.Click += new System.EventHandler(this.btnColar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::DecriptString.Properties.Resources.MensagemOriginal;
            this.pictureBox1.Location = new System.Drawing.Point(309, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(315, 49);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // btnEditParam
            // 
            this.btnEditParam.BackColor = System.Drawing.Color.Yellow;
            this.btnEditParam.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEditParam.FlatAppearance.BorderSize = 0;
            this.btnEditParam.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditParam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnEditParam.Location = new System.Drawing.Point(804, 91);
            this.btnEditParam.Name = "btnEditParam";
            this.btnEditParam.Size = new System.Drawing.Size(120, 23);
            this.btnEditParam.TabIndex = 8;
            this.btnEditParam.Text = "Editar Parametro";
            this.btnEditParam.UseVisualStyleBackColor = false;
            this.btnEditParam.Click += new System.EventHandler(this.btnEditParam_Click);
            // 
            // txtParametro
            // 
            this.txtParametro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtParametro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtParametro.ForeColor = System.Drawing.Color.Red;
            this.txtParametro.Location = new System.Drawing.Point(698, 91);
            this.txtParametro.Name = "txtParametro";
            this.txtParametro.ReadOnly = true;
            this.txtParametro.Size = new System.Drawing.Size(100, 23);
            this.txtParametro.TabIndex = 11;
            this.txtParametro.Text = "padrao";
            this.txtParametro.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.Image")));
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(245, 80);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(196, 45);
            this.btnCancelar.TabIndex = 12;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(728, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 17);
            this.label1.TabIndex = 13;
            this.label1.Text = "Parâmetro de Criptografia";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(668, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 25);
            this.label2.TabIndex = 14;
            this.label2.Text = "?";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // tabControlCriptografar
            // 
            this.tabControlCriptografar.Controls.Add(this.tabCriptografar);
            this.tabControlCriptografar.Controls.Add(this.tabCriptografado);
            this.tabControlCriptografar.Location = new System.Drawing.Point(12, 12);
            this.tabControlCriptografar.Name = "tabControlCriptografar";
            this.tabControlCriptografar.SelectedIndex = 0;
            this.tabControlCriptografar.Size = new System.Drawing.Size(951, 601);
            this.tabControlCriptografar.TabIndex = 15;
            // 
            // tabCriptografar
            // 
            this.tabCriptografar.BackColor = System.Drawing.Color.Teal;
            this.tabCriptografar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabCriptografar.Controls.Add(this.btnCriptografar);
            this.tabCriptografar.Controls.Add(this.label1);
            this.tabCriptografar.Controls.Add(this.label2);
            this.tabCriptografar.Controls.Add(this.pictureBox1);
            this.tabCriptografar.Controls.Add(this.btnCancelar);
            this.tabCriptografar.Controls.Add(this.richOriginal);
            this.tabCriptografar.Controls.Add(this.txtParametro);
            this.tabCriptografar.Controls.Add(this.btnEditParam);
            this.tabCriptografar.Controls.Add(this.btnColar);
            this.tabCriptografar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabCriptografar.Location = new System.Drawing.Point(4, 22);
            this.tabCriptografar.Name = "tabCriptografar";
            this.tabCriptografar.Padding = new System.Windows.Forms.Padding(3);
            this.tabCriptografar.Size = new System.Drawing.Size(943, 575);
            this.tabCriptografar.TabIndex = 0;
            this.tabCriptografar.Text = "Criptografar";
            // 
            // tabCriptografado
            // 
            this.tabCriptografado.BackColor = System.Drawing.Color.Teal;
            this.tabCriptografado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabCriptografado.Controls.Add(this.btnVoltar);
            this.tabCriptografado.Controls.Add(this.btnSalvar);
            this.tabCriptografado.Controls.Add(this.btnEnviarEmail);
            this.tabCriptografado.Controls.Add(this.btnCancel);
            this.tabCriptografado.Controls.Add(this.btnCopiar);
            this.tabCriptografado.Controls.Add(this.label3);
            this.tabCriptografado.Controls.Add(this.richCriptografado);
            this.tabCriptografado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabCriptografado.Location = new System.Drawing.Point(4, 22);
            this.tabCriptografado.Name = "tabCriptografado";
            this.tabCriptografado.Padding = new System.Windows.Forms.Padding(3);
            this.tabCriptografado.Size = new System.Drawing.Size(943, 575);
            this.tabCriptografado.TabIndex = 1;
            this.tabCriptografado.Text = "Criptografado";
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoltar.ForeColor = System.Drawing.Color.Black;
            this.btnVoltar.Location = new System.Drawing.Point(19, 533);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(203, 33);
            this.btnVoltar.TabIndex = 17;
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.UseVisualStyleBackColor = true;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnSalvar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalvar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar.ForeColor = System.Drawing.Color.White;
            this.btnSalvar.Image = ((System.Drawing.Image)(resources.GetObject("btnSalvar.Image")));
            this.btnSalvar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalvar.Location = new System.Drawing.Point(499, 46);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(177, 33);
            this.btnSalvar.TabIndex = 16;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            // 
            // btnEnviarEmail
            // 
            this.btnEnviarEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnEnviarEmail.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEnviarEmail.FlatAppearance.BorderSize = 0;
            this.btnEnviarEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviarEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviarEmail.ForeColor = System.Drawing.Color.White;
            this.btnEnviarEmail.Image = ((System.Drawing.Image)(resources.GetObject("btnEnviarEmail.Image")));
            this.btnEnviarEmail.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnviarEmail.Location = new System.Drawing.Point(19, 46);
            this.btnEnviarEmail.Name = "btnEnviarEmail";
            this.btnEnviarEmail.Size = new System.Drawing.Size(177, 33);
            this.btnEnviarEmail.TabIndex = 13;
            this.btnEnviarEmail.Text = "Enviar Por E-mail";
            this.btnEnviarEmail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEnviarEmail.UseVisualStyleBackColor = false;
            this.btnEnviarEmail.Click += new System.EventHandler(this.btnEnviarEmail_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(746, 46);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(180, 33);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnCopiar
            // 
            this.btnCopiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCopiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCopiar.FlatAppearance.BorderSize = 0;
            this.btnCopiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopiar.ForeColor = System.Drawing.Color.White;
            this.btnCopiar.Image = ((System.Drawing.Image)(resources.GetObject("btnCopiar.Image")));
            this.btnCopiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCopiar.Location = new System.Drawing.Point(259, 46);
            this.btnCopiar.Name = "btnCopiar";
            this.btnCopiar.Size = new System.Drawing.Size(178, 33);
            this.btnCopiar.TabIndex = 12;
            this.btnCopiar.Text = "Copiar Mensagem";
            this.btnCopiar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCopiar.UseVisualStyleBackColor = false;
            this.btnCopiar.Click += new System.EventHandler(this.btnCopiar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Yellow;
            this.label3.Location = new System.Drawing.Point(356, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(233, 25);
            this.label3.TabIndex = 15;
            this.label3.Text = "Mensagem Criptografada";
            // 
            // richCriptografado
            // 
            this.richCriptografado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.richCriptografado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richCriptografado.ForeColor = System.Drawing.Color.White;
            this.richCriptografado.Location = new System.Drawing.Point(19, 85);
            this.richCriptografado.Name = "richCriptografado";
            this.richCriptografado.ReadOnly = true;
            this.richCriptografado.Size = new System.Drawing.Size(907, 438);
            this.richCriptografado.TabIndex = 14;
            this.richCriptografado.Text = "";
            // 
            // frmCriptografar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(975, 625);
            this.Controls.Add(this.tabControlCriptografar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmCriptografar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Criptografar";
            this.Load += new System.EventHandler(this.frmCriptografar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabControlCriptografar.ResumeLayout(false);
            this.tabCriptografar.ResumeLayout(false);
            this.tabCriptografar.PerformLayout();
            this.tabCriptografado.ResumeLayout(false);
            this.tabCriptografado.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCriptografar;
        private System.Windows.Forms.RichTextBox richOriginal;
        private System.Windows.Forms.Button btnColar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnEditParam;
        private System.Windows.Forms.TextBox txtParametro;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl tabControlCriptografar;
        private System.Windows.Forms.TabPage tabCriptografar;
        private System.Windows.Forms.TabPage tabCriptografado;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnEnviarEmail;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCopiar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox richCriptografado;
        private System.Windows.Forms.Button btnVoltar;
    }
}