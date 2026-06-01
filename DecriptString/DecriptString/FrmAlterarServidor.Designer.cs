namespace DecriptString
{
    partial class FrmAlterarServidor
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label iDLabel;
            System.Windows.Forms.Label portaLabel;
            System.Windows.Forms.Label segurancaLabel;
            System.Windows.Forms.Label senhaLabel;
            System.Windows.Forms.Label servidorLabel;
            System.Windows.Forms.Label usuarioLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAlterarServidor));
            this.dadosAcessoServidorEmailBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.txtSrvidor = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.cbbPorta = new System.Windows.Forms.ComboBox();
            this.cbbSeguranca = new System.Windows.Forms.ComboBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnCadastrar = new System.Windows.Forms.Button();
            this.barraMenu = new System.Windows.Forms.Panel();
            this.btnFechar = new System.Windows.Forms.PictureBox();
            iDLabel = new System.Windows.Forms.Label();
            portaLabel = new System.Windows.Forms.Label();
            segurancaLabel = new System.Windows.Forms.Label();
            senhaLabel = new System.Windows.Forms.Label();
            servidorLabel = new System.Windows.Forms.Label();
            usuarioLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dadosAcessoServidorEmailBindingSource)).BeginInit();
            this.barraMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnFechar)).BeginInit();
            this.SuspendLayout();
            // 
            // iDLabel
            // 
            iDLabel.AutoSize = true;
            iDLabel.BackColor = System.Drawing.Color.Transparent;
            iDLabel.ForeColor = System.Drawing.Color.White;
            iDLabel.Location = new System.Drawing.Point(176, 68);
            iDLabel.Name = "iDLabel";
            iDLabel.Size = new System.Drawing.Size(21, 13);
            iDLabel.TabIndex = 1;
            iDLabel.Text = "ID:";
            // 
            // portaLabel
            // 
            portaLabel.AutoSize = true;
            portaLabel.BackColor = System.Drawing.Color.Transparent;
            portaLabel.ForeColor = System.Drawing.Color.White;
            portaLabel.Location = new System.Drawing.Point(162, 172);
            portaLabel.Name = "portaLabel";
            portaLabel.Size = new System.Drawing.Size(35, 13);
            portaLabel.TabIndex = 3;
            portaLabel.Text = "Porta:";
            // 
            // segurancaLabel
            // 
            segurancaLabel.AutoSize = true;
            segurancaLabel.BackColor = System.Drawing.Color.Transparent;
            segurancaLabel.ForeColor = System.Drawing.Color.White;
            segurancaLabel.Location = new System.Drawing.Point(135, 198);
            segurancaLabel.Name = "segurancaLabel";
            segurancaLabel.Size = new System.Drawing.Size(62, 13);
            segurancaLabel.TabIndex = 5;
            segurancaLabel.Text = "Seguranca:";
            // 
            // senhaLabel
            // 
            senhaLabel.AutoSize = true;
            senhaLabel.BackColor = System.Drawing.Color.Transparent;
            senhaLabel.ForeColor = System.Drawing.Color.White;
            senhaLabel.Location = new System.Drawing.Point(156, 146);
            senhaLabel.Name = "senhaLabel";
            senhaLabel.Size = new System.Drawing.Size(41, 13);
            senhaLabel.TabIndex = 7;
            senhaLabel.Text = "Senha:";
            // 
            // servidorLabel
            // 
            servidorLabel.AutoSize = true;
            servidorLabel.BackColor = System.Drawing.Color.Transparent;
            servidorLabel.ForeColor = System.Drawing.Color.White;
            servidorLabel.Location = new System.Drawing.Point(148, 94);
            servidorLabel.Name = "servidorLabel";
            servidorLabel.Size = new System.Drawing.Size(49, 13);
            servidorLabel.TabIndex = 9;
            servidorLabel.Text = "Servidor:";
            // 
            // usuarioLabel
            // 
            usuarioLabel.AutoSize = true;
            usuarioLabel.BackColor = System.Drawing.Color.Transparent;
            usuarioLabel.ForeColor = System.Drawing.Color.White;
            usuarioLabel.Location = new System.Drawing.Point(151, 120);
            usuarioLabel.Name = "usuarioLabel";
            usuarioLabel.Size = new System.Drawing.Size(46, 13);
            usuarioLabel.TabIndex = 11;
            usuarioLabel.Text = "Usuario:";
            // 
            // dadosAcessoServidorEmailBindingSource
            // 
            this.dadosAcessoServidorEmailBindingSource.DataSource = typeof(Decript.Email.DadosAcessoServidorEmail);
            // 
            // txtId
            // 
            this.txtId.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "ID", true));
            this.txtId.Location = new System.Drawing.Point(200, 65);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(56, 20);
            this.txtId.TabIndex = 0;
            // 
            // txtSenha
            // 
            this.txtSenha.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Senha", true));
            this.txtSenha.Location = new System.Drawing.Point(200, 143);
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.ReadOnly = true;
            this.txtSenha.Size = new System.Drawing.Size(125, 20);
            this.txtSenha.TabIndex = 3;
            this.txtSenha.UseSystemPasswordChar = true;
            // 
            // txtSrvidor
            // 
            this.txtSrvidor.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Servidor", true));
            this.txtSrvidor.Location = new System.Drawing.Point(200, 91);
            this.txtSrvidor.Name = "txtSrvidor";
            this.txtSrvidor.ReadOnly = true;
            this.txtSrvidor.Size = new System.Drawing.Size(173, 20);
            this.txtSrvidor.TabIndex = 1;
            // 
            // txtEmail
            // 
            this.txtEmail.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Usuario", true));
            this.txtEmail.Location = new System.Drawing.Point(200, 117);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new System.Drawing.Size(173, 20);
            this.txtEmail.TabIndex = 2;
            // 
            // cbbPorta
            // 
            this.cbbPorta.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Porta", true));
            this.cbbPorta.Enabled = false;
            this.cbbPorta.FormattingEnabled = true;
            this.cbbPorta.Location = new System.Drawing.Point(200, 169);
            this.cbbPorta.Name = "cbbPorta";
            this.cbbPorta.Size = new System.Drawing.Size(69, 21);
            this.cbbPorta.TabIndex = 4;
            // 
            // cbbSeguranca
            // 
            this.cbbSeguranca.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Seguranca", true));
            this.cbbSeguranca.Enabled = false;
            this.cbbSeguranca.FormattingEnabled = true;
            this.cbbSeguranca.Location = new System.Drawing.Point(200, 198);
            this.cbbSeguranca.Name = "cbbSeguranca";
            this.cbbSeguranca.Size = new System.Drawing.Size(108, 21);
            this.cbbSeguranca.TabIndex = 5;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Olive;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(336, 255);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(117, 43);
            this.btnCancelar.TabIndex = 8;
            this.btnCancelar.Text = "&Fechar/Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpar.FlatAppearance.BorderSize = 0;
            this.btnLimpar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Olive;
            this.btnLimpar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue;
            this.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpar.ForeColor = System.Drawing.Color.White;
            this.btnLimpar.Location = new System.Drawing.Point(203, 255);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(117, 43);
            this.btnLimpar.TabIndex = 7;
            this.btnLimpar.Text = "&Limpar";
            this.btnLimpar.UseVisualStyleBackColor = false;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnCadastrar
            // 
            this.btnCadastrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCadastrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCadastrar.FlatAppearance.BorderSize = 0;
            this.btnCadastrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Olive;
            this.btnCadastrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue;
            this.btnCadastrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCadastrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastrar.ForeColor = System.Drawing.Color.White;
            this.btnCadastrar.Location = new System.Drawing.Point(70, 255);
            this.btnCadastrar.Name = "btnCadastrar";
            this.btnCadastrar.Size = new System.Drawing.Size(117, 43);
            this.btnCadastrar.TabIndex = 6;
            this.btnCadastrar.Text = "&Atualizar";
            this.btnCadastrar.UseVisualStyleBackColor = false;
            this.btnCadastrar.Click += new System.EventHandler(this.btnCadastrar_Click);
            // 
            // barraMenu
            // 
            this.barraMenu.Controls.Add(this.btnFechar);
            this.barraMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraMenu.Location = new System.Drawing.Point(0, 0);
            this.barraMenu.Name = "barraMenu";
            this.barraMenu.Size = new System.Drawing.Size(509, 30);
            this.barraMenu.TabIndex = 18;
            this.barraMenu.MouseDown += new System.Windows.Forms.MouseEventHandler(this.barraMenu_MouseDown);
            // 
            // btnFechar
            // 
            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.Image = ((System.Drawing.Image)(resources.GetObject("btnFechar.Image")));
            this.btnFechar.Location = new System.Drawing.Point(477, 3);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(20, 20);
            this.btnFechar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnFechar.TabIndex = 8;
            this.btnFechar.TabStop = false;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // FrmAlterarServidor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(509, 335);
            this.Controls.Add(this.barraMenu);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnCadastrar);
            this.Controls.Add(this.cbbSeguranca);
            this.Controls.Add(this.cbbPorta);
            this.Controls.Add(iDLabel);
            this.Controls.Add(this.txtId);
            this.Controls.Add(portaLabel);
            this.Controls.Add(segurancaLabel);
            this.Controls.Add(senhaLabel);
            this.Controls.Add(this.txtSenha);
            this.Controls.Add(servidorLabel);
            this.Controls.Add(this.txtSrvidor);
            this.Controls.Add(usuarioLabel);
            this.Controls.Add(this.txtEmail);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmAlterarServidor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmAlterarServidor";
            this.Load += new System.EventHandler(this.FrmAlterarServidor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dadosAcessoServidorEmailBindingSource)).EndInit();
            this.barraMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnFechar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource dadosAcessoServidorEmailBindingSource;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Panel barraMenu;
        private System.Windows.Forms.PictureBox btnFechar;
        public System.Windows.Forms.TextBox txtId;
        public System.Windows.Forms.TextBox txtSenha;
        public System.Windows.Forms.TextBox txtSrvidor;
        public System.Windows.Forms.TextBox txtEmail;
        public System.Windows.Forms.ComboBox cbbPorta;
        public System.Windows.Forms.ComboBox cbbSeguranca;
    }
}