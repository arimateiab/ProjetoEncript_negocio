namespace DecriptString
{
    partial class FrmCadastrarEmail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCadastrarEmail));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtId = new System.Windows.Forms.TextBox();
            this.dadosAcessoServidorEmailBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtSrvidor = new System.Windows.Forms.TextBox();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.txtConfirmaSenha = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbSeguranca = new System.Windows.Forms.ComboBox();
            this.cbbPorta = new System.Windows.Forms.ComboBox();
            this.gpbEmail = new System.Windows.Forms.GroupBox();
            this.btnTestarConeao = new System.Windows.Forms.Button();
            this.btnAlterar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnCadastrar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.dadosAcessoServidorEmailDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnResetar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dadosAcessoServidorEmailBindingSource)).BeginInit();
            this.gpbEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dadosAcessoServidorEmailDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // txtId
            // 
            this.txtId.BackColor = System.Drawing.Color.DarkTurquoise;
            this.txtId.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "ID", true));
            this.txtId.ForeColor = System.Drawing.Color.White;
            this.txtId.Location = new System.Drawing.Point(116, 19);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(60, 20);
            this.txtId.TabIndex = 0;
            // 
            // dadosAcessoServidorEmailBindingSource
            // 
            this.dadosAcessoServidorEmailBindingSource.DataSource = typeof(Decript.Email.DadosAcessoServidorEmail);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.DarkTurquoise;
            this.txtEmail.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Usuario", true));
            this.txtEmail.ForeColor = System.Drawing.Color.White;
            this.txtEmail.Location = new System.Drawing.Point(116, 47);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(353, 20);
            this.txtEmail.TabIndex = 1;
            // 
            // txtSrvidor
            // 
            this.txtSrvidor.BackColor = System.Drawing.Color.DarkTurquoise;
            this.txtSrvidor.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Servidor", true));
            this.txtSrvidor.ForeColor = System.Drawing.Color.White;
            this.txtSrvidor.Location = new System.Drawing.Point(116, 75);
            this.txtSrvidor.Name = "txtSrvidor";
            this.txtSrvidor.Size = new System.Drawing.Size(353, 20);
            this.txtSrvidor.TabIndex = 2;
            // 
            // txtSenha
            // 
            this.txtSenha.BackColor = System.Drawing.Color.DarkTurquoise;
            this.txtSenha.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Senha", true));
            this.txtSenha.ForeColor = System.Drawing.Color.White;
            this.txtSenha.Location = new System.Drawing.Point(116, 103);
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.Size = new System.Drawing.Size(176, 20);
            this.txtSenha.TabIndex = 3;
            this.txtSenha.UseSystemPasswordChar = true;
            // 
            // txtConfirmaSenha
            // 
            this.txtConfirmaSenha.BackColor = System.Drawing.Color.DarkTurquoise;
            this.txtConfirmaSenha.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Senha", true));
            this.txtConfirmaSenha.ForeColor = System.Drawing.Color.White;
            this.txtConfirmaSenha.Location = new System.Drawing.Point(116, 131);
            this.txtConfirmaSenha.Name = "txtConfirmaSenha";
            this.txtConfirmaSenha.Size = new System.Drawing.Size(176, 20);
            this.txtConfirmaSenha.TabIndex = 4;
            this.txtConfirmaSenha.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(95, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(74, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "E-mail";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(61, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Servidor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(72, 109);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Senha";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(15, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Confirmar Senha";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(47, 167);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "Segurança";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(78, 196);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Porta";
            // 
            // cbbSeguranca
            // 
            this.cbbSeguranca.BackColor = System.Drawing.Color.DarkTurquoise;
            this.cbbSeguranca.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Seguranca", true));
            this.cbbSeguranca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSeguranca.ForeColor = System.Drawing.Color.White;
            this.cbbSeguranca.FormattingEnabled = true;
            this.cbbSeguranca.Items.AddRange(new object[] {
            "0",
            "1"});
            this.cbbSeguranca.Location = new System.Drawing.Point(116, 159);
            this.cbbSeguranca.Name = "cbbSeguranca";
            this.cbbSeguranca.Size = new System.Drawing.Size(121, 21);
            this.cbbSeguranca.TabIndex = 5;
            // 
            // cbbPorta
            // 
            this.cbbPorta.BackColor = System.Drawing.Color.DarkTurquoise;
            this.cbbPorta.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.dadosAcessoServidorEmailBindingSource, "Porta", true));
            this.cbbPorta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPorta.ForeColor = System.Drawing.Color.White;
            this.cbbPorta.FormattingEnabled = true;
            this.cbbPorta.Items.AddRange(new object[] {
            "587",
            "465"});
            this.cbbPorta.Location = new System.Drawing.Point(116, 188);
            this.cbbPorta.Name = "cbbPorta";
            this.cbbPorta.Size = new System.Drawing.Size(121, 21);
            this.cbbPorta.TabIndex = 6;
            // 
            // gpbEmail
            // 
            this.gpbEmail.BackColor = System.Drawing.Color.Transparent;
            this.gpbEmail.Controls.Add(this.btnTestarConeao);
            this.gpbEmail.Controls.Add(this.btnAlterar);
            this.gpbEmail.Controls.Add(this.btnLimpar);
            this.gpbEmail.Controls.Add(this.btnCadastrar);
            this.gpbEmail.Controls.Add(this.txtId);
            this.gpbEmail.Controls.Add(this.cbbPorta);
            this.gpbEmail.Controls.Add(this.txtEmail);
            this.gpbEmail.Controls.Add(this.cbbSeguranca);
            this.gpbEmail.Controls.Add(this.txtSrvidor);
            this.gpbEmail.Controls.Add(this.label7);
            this.gpbEmail.Controls.Add(this.txtSenha);
            this.gpbEmail.Controls.Add(this.label6);
            this.gpbEmail.Controls.Add(this.txtConfirmaSenha);
            this.gpbEmail.Controls.Add(this.label5);
            this.gpbEmail.Controls.Add(this.label1);
            this.gpbEmail.Controls.Add(this.label4);
            this.gpbEmail.Controls.Add(this.label2);
            this.gpbEmail.Controls.Add(this.label3);
            this.gpbEmail.Enabled = false;
            this.gpbEmail.Location = new System.Drawing.Point(12, 52);
            this.gpbEmail.Name = "gpbEmail";
            this.gpbEmail.Size = new System.Drawing.Size(507, 266);
            this.gpbEmail.TabIndex = 4;
            this.gpbEmail.TabStop = false;
            this.gpbEmail.Text = "Cadastrar Email";
            // 
            // btnTestarConeao
            // 
            this.btnTestarConeao.BackColor = System.Drawing.Color.Green;
            this.btnTestarConeao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestarConeao.FlatAppearance.BorderSize = 0;
            this.btnTestarConeao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestarConeao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTestarConeao.ForeColor = System.Drawing.Color.Yellow;
            this.btnTestarConeao.Image = ((System.Drawing.Image)(resources.GetObject("btnTestarConeao.Image")));
            this.btnTestarConeao.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTestarConeao.Location = new System.Drawing.Point(151, 216);
            this.btnTestarConeao.Name = "btnTestarConeao";
            this.btnTestarConeao.Size = new System.Drawing.Size(90, 40);
            this.btnTestarConeao.TabIndex = 8;
            this.btnTestarConeao.Text = "&Testar";
            this.btnTestarConeao.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTestarConeao.UseVisualStyleBackColor = false;
            this.btnTestarConeao.Click += new System.EventHandler(this.btnTestarConeao_Click);
            // 
            // btnAlterar
            // 
            this.btnAlterar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnAlterar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlterar.FlatAppearance.BorderSize = 0;
            this.btnAlterar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnAlterar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnAlterar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlterar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlterar.ForeColor = System.Drawing.Color.White;
            this.btnAlterar.Image = ((System.Drawing.Image)(resources.GetObject("btnAlterar.Image")));
            this.btnAlterar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlterar.Location = new System.Drawing.Point(379, 216);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(90, 40);
            this.btnAlterar.TabIndex = 10;
            this.btnAlterar.Text = "Alterar";
            this.btnAlterar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAlterar.UseVisualStyleBackColor = false;
            this.btnAlterar.Click += new System.EventHandler(this.btnAlterar_Click_1);
            // 
            // btnLimpar
            // 
            this.btnLimpar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnLimpar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnLimpar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpar.FlatAppearance.BorderSize = 0;
            this.btnLimpar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnLimpar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpar.ForeColor = System.Drawing.Color.White;
            this.btnLimpar.Image = ((System.Drawing.Image)(resources.GetObject("btnLimpar.Image")));
            this.btnLimpar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpar.Location = new System.Drawing.Point(37, 216);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(90, 40);
            this.btnLimpar.TabIndex = 7;
            this.btnLimpar.Text = "&Limpar";
            this.btnLimpar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLimpar.UseVisualStyleBackColor = false;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnCadastrar
            // 
            this.btnCadastrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCadastrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCadastrar.Enabled = false;
            this.btnCadastrar.FlatAppearance.BorderSize = 0;
            this.btnCadastrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnCadastrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnCadastrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCadastrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastrar.ForeColor = System.Drawing.Color.White;
            this.btnCadastrar.Image = ((System.Drawing.Image)(resources.GetObject("btnCadastrar.Image")));
            this.btnCadastrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCadastrar.Location = new System.Drawing.Point(265, 216);
            this.btnCadastrar.Name = "btnCadastrar";
            this.btnCadastrar.Size = new System.Drawing.Size(90, 40);
            this.btnCadastrar.TabIndex = 9;
            this.btnCadastrar.Text = "&Salvar";
            this.btnCadastrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCadastrar.UseVisualStyleBackColor = false;
            this.btnCadastrar.Click += new System.EventHandler(this.btnCadastrar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.Image")));
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(282, 440);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(139, 40);
            this.btnCancelar.TabIndex = 0;
            this.btnCancelar.Text = "&Fechar/Cancelar";
            this.btnCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // dadosAcessoServidorEmailDataGridView
            // 
            this.dadosAcessoServidorEmailDataGridView.AllowUserToAddRows = false;
            this.dadosAcessoServidorEmailDataGridView.AllowUserToDeleteRows = false;
            this.dadosAcessoServidorEmailDataGridView.AllowUserToResizeColumns = false;
            this.dadosAcessoServidorEmailDataGridView.AllowUserToResizeRows = false;
            this.dadosAcessoServidorEmailDataGridView.AutoGenerateColumns = false;
            this.dadosAcessoServidorEmailDataGridView.BackgroundColor = System.Drawing.Color.Teal;
            this.dadosAcessoServidorEmailDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dadosAcessoServidorEmailDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dadosAcessoServidorEmailDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dadosAcessoServidorEmailDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dadosAcessoServidorEmailDataGridView.ColumnHeadersHeight = 20;
            this.dadosAcessoServidorEmailDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dadosAcessoServidorEmailDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn6});
            this.dadosAcessoServidorEmailDataGridView.DataSource = this.dadosAcessoServidorEmailBindingSource;
            this.dadosAcessoServidorEmailDataGridView.EnableHeadersVisualStyles = false;
            this.dadosAcessoServidorEmailDataGridView.GridColor = System.Drawing.Color.White;
            this.dadosAcessoServidorEmailDataGridView.Location = new System.Drawing.Point(12, 322);
            this.dadosAcessoServidorEmailDataGridView.MultiSelect = false;
            this.dadosAcessoServidorEmailDataGridView.Name = "dadosAcessoServidorEmailDataGridView";
            this.dadosAcessoServidorEmailDataGridView.ReadOnly = true;
            this.dadosAcessoServidorEmailDataGridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dadosAcessoServidorEmailDataGridView.RowHeadersVisible = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dadosAcessoServidorEmailDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dadosAcessoServidorEmailDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dadosAcessoServidorEmailDataGridView.Size = new System.Drawing.Size(508, 111);
            this.dadosAcessoServidorEmailDataGridView.TabIndex = 5;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn1.HeaderText = "ID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 40;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Servidor";
            this.dataGridViewTextBoxColumn2.HeaderText = "Servidor";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 150;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Usuario";
            this.dataGridViewTextBoxColumn3.HeaderText = "Usuario";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 150;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Senha";
            this.dataGridViewTextBoxColumn4.HeaderText = "Senha";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 110;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Porta";
            this.dataGridViewTextBoxColumn6.HeaderText = "Port";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Width = 50;
            // 
            // btnResetar
            // 
            this.btnResetar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnResetar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetar.FlatAppearance.BorderSize = 0;
            this.btnResetar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnResetar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnResetar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetar.ForeColor = System.Drawing.Color.White;
            this.btnResetar.Image = ((System.Drawing.Image)(resources.GetObject("btnResetar.Image")));
            this.btnResetar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnResetar.Location = new System.Drawing.Point(429, 440);
            this.btnResetar.Name = "btnResetar";
            this.btnResetar.Size = new System.Drawing.Size(90, 40);
            this.btnResetar.TabIndex = 1;
            this.btnResetar.Text = "Resetar";
            this.btnResetar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnResetar.UseVisualStyleBackColor = false;
            this.btnResetar.Click += new System.EventHandler(this.btnResetar_Click);
            // 
            // btnNovo
            // 
            this.btnNovo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnNovo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnNovo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNovo.ForeColor = System.Drawing.Color.White;
            this.btnNovo.Image = ((System.Drawing.Image)(resources.GetObject("btnNovo.Image")));
            this.btnNovo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNovo.Location = new System.Drawing.Point(12, 7);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(90, 40);
            this.btnNovo.TabIndex = 11;
            this.btnNovo.Text = "&Novo";
            this.btnNovo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNovo.UseVisualStyleBackColor = false;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // FrmCadastrarEmail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(531, 485);
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.btnResetar);
            this.Controls.Add(this.dadosAcessoServidorEmailDataGridView);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.gpbEmail);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCadastrarEmail";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmCadastrarEmail";
            this.Load += new System.EventHandler(this.FrmCadastrarEmail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dadosAcessoServidorEmailBindingSource)).EndInit();
            this.gpbEmail.ResumeLayout(false);
            this.gpbEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dadosAcessoServidorEmailDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSrvidor;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.TextBox txtConfirmaSenha;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbbSeguranca;
        private System.Windows.Forms.ComboBox cbbPorta;
        private System.Windows.Forms.GroupBox gpbEmail;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.BindingSource dadosAcessoServidorEmailBindingSource;
        private System.Windows.Forms.DataGridView dadosAcessoServidorEmailDataGridView;
        private System.Windows.Forms.Button btnAlterar;
        private System.Windows.Forms.Button btnResetar;
        private System.Windows.Forms.Button btnTestarConeao;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.Button btnNovo;
    }
}