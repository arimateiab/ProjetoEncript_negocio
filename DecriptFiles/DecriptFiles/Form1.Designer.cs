namespace DecriptFiles
{
    partial class frmManipulando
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
            this.txtOrigin = new System.Windows.Forms.TextBox();
            this.txtDetinCripit = new System.Windows.Forms.TextBox();
            this.btnCript = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDecritp = new System.Windows.Forms.Button();
            this.txtOriginCript = new System.Windows.Forms.TextBox();
            this.txtDestinDescripit = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnOrig = new System.Windows.Forms.Button();
            this.btnDesti = new System.Windows.Forms.Button();
            this.btnOrigCrip = new System.Windows.Forms.Button();
            this.btnDestiDescript = new System.Windows.Forms.Button();
            this.lblKey = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtOrigin
            // 
            this.txtOrigin.Location = new System.Drawing.Point(37, 42);
            this.txtOrigin.Name = "txtOrigin";
            this.txtOrigin.Size = new System.Drawing.Size(283, 20);
            this.txtOrigin.TabIndex = 0;
            // 
            // txtDetinCripit
            // 
            this.txtDetinCripit.Location = new System.Drawing.Point(37, 85);
            this.txtDetinCripit.Name = "txtDetinCripit";
            this.txtDetinCripit.Size = new System.Drawing.Size(283, 20);
            this.txtDetinCripit.TabIndex = 0;
            // 
            // btnCript
            // 
            this.btnCript.Location = new System.Drawing.Point(381, 42);
            this.btnCript.Name = "btnCript";
            this.btnCript.Size = new System.Drawing.Size(87, 63);
            this.btnCript.TabIndex = 1;
            this.btnCript.Text = "Encript";
            this.btnCript.UseVisualStyleBackColor = true;
            this.btnCript.Click += new System.EventHandler(this.btnCript_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(74, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(301, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "CRIPTOGRAFANDO E DESCRIPTOGRAFANDO ARQUIVOS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Original";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(34, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Criptografado";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDesti);
            this.groupBox1.Controls.Add(this.btnOrig);
            this.groupBox1.Controls.Add(this.btnCript);
            this.groupBox1.Controls.Add(this.txtOrigin);
            this.groupBox1.Controls.Add(this.txtDetinCripit);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(32, 41);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(502, 133);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Criptografando";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnDestiDescript);
            this.groupBox2.Controls.Add(this.btnDecritp);
            this.groupBox2.Controls.Add(this.btnOrigCrip);
            this.groupBox2.Controls.Add(this.txtOriginCript);
            this.groupBox2.Controls.Add(this.txtDestinDescripit);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(32, 191);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(502, 133);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Descriptografando";
            // 
            // btnDecritp
            // 
            this.btnDecritp.Location = new System.Drawing.Point(381, 42);
            this.btnDecritp.Name = "btnDecritp";
            this.btnDecritp.Size = new System.Drawing.Size(87, 63);
            this.btnDecritp.TabIndex = 1;
            this.btnDecritp.Text = "Decript";
            this.btnDecritp.UseVisualStyleBackColor = true;
            this.btnDecritp.Click += new System.EventHandler(this.btnDecritp_Click);
            // 
            // txtOriginCript
            // 
            this.txtOriginCript.Location = new System.Drawing.Point(37, 42);
            this.txtOriginCript.Name = "txtOriginCript";
            this.txtOriginCript.Size = new System.Drawing.Size(283, 20);
            this.txtOriginCript.TabIndex = 0;
            // 
            // txtDestinDescripit
            // 
            this.txtDestinDescripit.Location = new System.Drawing.Point(37, 85);
            this.txtDestinDescripit.Name = "txtDestinDescripit";
            this.txtDestinDescripit.Size = new System.Drawing.Size(283, 20);
            this.txtDestinDescripit.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(37, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Descriptografado";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(37, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Criptografado";
            // 
            // btnOrig
            // 
            this.btnOrig.Location = new System.Drawing.Point(327, 42);
            this.btnOrig.Name = "btnOrig";
            this.btnOrig.Size = new System.Drawing.Size(48, 23);
            this.btnOrig.TabIndex = 4;
            this.btnOrig.Text = ". . .";
            this.btnOrig.UseVisualStyleBackColor = true;
            this.btnOrig.Click += new System.EventHandler(this.btnOrig_Click);
            // 
            // btnDesti
            // 
            this.btnDesti.Location = new System.Drawing.Point(326, 82);
            this.btnDesti.Name = "btnDesti";
            this.btnDesti.Size = new System.Drawing.Size(48, 23);
            this.btnDesti.TabIndex = 4;
            this.btnDesti.Text = ". . .";
            this.btnDesti.UseVisualStyleBackColor = true;
            this.btnDesti.Click += new System.EventHandler(this.btnDesti_Click);
            // 
            // btnOrigCrip
            // 
            this.btnOrigCrip.Location = new System.Drawing.Point(327, 42);
            this.btnOrigCrip.Name = "btnOrigCrip";
            this.btnOrigCrip.Size = new System.Drawing.Size(48, 23);
            this.btnOrigCrip.TabIndex = 4;
            this.btnOrigCrip.Text = ". . .";
            this.btnOrigCrip.UseVisualStyleBackColor = true;
            this.btnOrigCrip.Click += new System.EventHandler(this.btnOrigCrip_Click);
            // 
            // btnDestiDescript
            // 
            this.btnDestiDescript.Location = new System.Drawing.Point(326, 82);
            this.btnDestiDescript.Name = "btnDestiDescript";
            this.btnDestiDescript.Size = new System.Drawing.Size(48, 23);
            this.btnDestiDescript.TabIndex = 4;
            this.btnDestiDescript.Text = ". . .";
            this.btnDestiDescript.UseVisualStyleBackColor = true;
            this.btnDestiDescript.Click += new System.EventHandler(this.btnDestiDescript_Click);
            // 
            // lblKey
            // 
            this.lblKey.AutoSize = true;
            this.lblKey.Location = new System.Drawing.Point(13, 336);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(16, 13);
            this.lblKey.TabIndex = 5;
            this.lblKey.Text = ". .";
            // 
            // frmManipulando
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(578, 361);
            this.Controls.Add(this.lblKey);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmManipulando";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manipulando arquivos para criptografar";
            this.Load += new System.EventHandler(this.frmManipulando_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtOrigin;
        private System.Windows.Forms.TextBox txtDetinCripit;
        private System.Windows.Forms.Button btnCript;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDesti;
        private System.Windows.Forms.Button btnOrig;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnDestiDescript;
        private System.Windows.Forms.Button btnDecritp;
        private System.Windows.Forms.Button btnOrigCrip;
        private System.Windows.Forms.TextBox txtOriginCript;
        private System.Windows.Forms.TextBox txtDestinDescripit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblKey;
    }
}

