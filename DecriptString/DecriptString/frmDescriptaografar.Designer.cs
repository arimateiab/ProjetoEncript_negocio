namespace DecriptString
{
    partial class frmDescriptaografar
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
            System.Windows.Forms.Label destinatarioLabel;
            System.Windows.Forms.Label assuntoLabel;
            System.Windows.Forms.Label corpoMensagemLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDescriptaografar));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnDescriptografar = new System.Windows.Forms.Button();
            this.richCriptografado = new System.Windows.Forms.RichTextBox();
            this.btnColar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtParametro = new System.Windows.Forms.TextBox();
            this.btnEditParam = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.mensagemDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataAcao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mensagemBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iDTextBox = new System.Windows.Forms.TextBox();
            this.destinatarioTextBox = new System.Windows.Forms.TextBox();
            this.assuntoTextBox = new System.Windows.Forms.TextBox();
            this.corpoMensagemTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnRenviarEmail = new System.Windows.Forms.Button();
            this.textoCriptografadoTextBox = new System.Windows.Forms.TextBox();
            this.tbltextosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ricReferencia = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.parametroTextBox = new System.Windows.Forms.TextBox();
            this.tbltextosDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Parametro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.parametroDeCriptografiaTextBox = new System.Windows.Forms.TextBox();
            iDLabel = new System.Windows.Forms.Label();
            destinatarioLabel = new System.Windows.Forms.Label();
            assuntoLabel = new System.Windows.Forms.Label();
            corpoMensagemLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mensagemDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mensagemBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbltextosBindingSource)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbltextosDataGridView)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // iDLabel
            // 
            iDLabel.AutoSize = true;
            iDLabel.Location = new System.Drawing.Point(7, 23);
            iDLabel.Name = "iDLabel";
            iDLabel.Size = new System.Drawing.Size(21, 13);
            iDLabel.TabIndex = 16;
            iDLabel.Text = "ID:";
            // 
            // destinatarioLabel
            // 
            destinatarioLabel.AutoSize = true;
            destinatarioLabel.Location = new System.Drawing.Point(62, 23);
            destinatarioLabel.Name = "destinatarioLabel";
            destinatarioLabel.Size = new System.Drawing.Size(66, 13);
            destinatarioLabel.TabIndex = 18;
            destinatarioLabel.Text = "Destinatario:";
            // 
            // assuntoLabel
            // 
            assuntoLabel.AutoSize = true;
            assuntoLabel.Location = new System.Drawing.Point(306, 23);
            assuntoLabel.Name = "assuntoLabel";
            assuntoLabel.Size = new System.Drawing.Size(48, 13);
            assuntoLabel.TabIndex = 19;
            assuntoLabel.Text = "Assunto:";
            // 
            // corpoMensagemLabel
            // 
            corpoMensagemLabel.AutoSize = true;
            corpoMensagemLabel.Location = new System.Drawing.Point(463, 23);
            corpoMensagemLabel.Name = "corpoMensagemLabel";
            corpoMensagemLabel.Size = new System.Drawing.Size(93, 13);
            corpoMensagemLabel.TabIndex = 20;
            corpoMensagemLabel.Text = "Corpo Mensagem:";
            // 
            // btnDescriptografar
            // 
            this.btnDescriptografar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnDescriptografar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDescriptografar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDescriptografar.FlatAppearance.BorderSize = 0;
            this.btnDescriptografar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDescriptografar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDescriptografar.ForeColor = System.Drawing.Color.White;
            this.btnDescriptografar.Image = ((System.Drawing.Image)(resources.GetObject("btnDescriptografar.Image")));
            this.btnDescriptografar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDescriptografar.Location = new System.Drawing.Point(901, 313);
            this.btnDescriptografar.Name = "btnDescriptografar";
            this.btnDescriptografar.Size = new System.Drawing.Size(185, 34);
            this.btnDescriptografar.TabIndex = 0;
            this.btnDescriptografar.Text = "Descriptografar";
            this.btnDescriptografar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDescriptografar.UseVisualStyleBackColor = false;
            this.btnDescriptografar.Click += new System.EventHandler(this.btnDescriptografar_Click);
            // 
            // richCriptografado
            // 
            this.richCriptografado.BackColor = System.Drawing.Color.Black;
            this.richCriptografado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richCriptografado.ForeColor = System.Drawing.Color.White;
            this.richCriptografado.Location = new System.Drawing.Point(10, 210);
            this.richCriptografado.Name = "richCriptografado";
            this.richCriptografado.Size = new System.Drawing.Size(1079, 101);
            this.richCriptografado.TabIndex = 1;
            this.richCriptografado.Text = "";
            // 
            // btnColar
            // 
            this.btnColar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnColar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnColar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnColar.FlatAppearance.BorderSize = 0;
            this.btnColar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnColar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnColar.ForeColor = System.Drawing.Color.White;
            this.btnColar.Image = ((System.Drawing.Image)(resources.GetObject("btnColar.Image")));
            this.btnColar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnColar.Location = new System.Drawing.Point(10, 313);
            this.btnColar.Name = "btnColar";
            this.btnColar.Size = new System.Drawing.Size(118, 34);
            this.btnColar.TabIndex = 3;
            this.btnColar.Text = "Colar";
            this.btnColar.UseVisualStyleBackColor = false;
            this.btnColar.Click += new System.EventHandler(this.btnColar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::DecriptString.Properties.Resources.MensagemCriptografada;
            this.pictureBox1.Location = new System.Drawing.Point(37, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(233, 35);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // txtParametro
            // 
            this.txtParametro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtParametro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtParametro.ForeColor = System.Drawing.Color.Red;
            this.txtParametro.Location = new System.Drawing.Point(822, 10);
            this.txtParametro.Name = "txtParametro";
            this.txtParametro.ReadOnly = true;
            this.txtParametro.Size = new System.Drawing.Size(100, 23);
            this.txtParametro.TabIndex = 13;
            this.txtParametro.Text = "padrao";
            this.txtParametro.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnEditParam
            // 
            this.btnEditParam.BackColor = System.Drawing.Color.Yellow;
            this.btnEditParam.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEditParam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditParam.FlatAppearance.BorderSize = 0;
            this.btnEditParam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditParam.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditParam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnEditParam.Image = ((System.Drawing.Image)(resources.GetObject("btnEditParam.Image")));
            this.btnEditParam.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditParam.Location = new System.Drawing.Point(928, 10);
            this.btnEditParam.Name = "btnEditParam";
            this.btnEditParam.Size = new System.Drawing.Size(158, 23);
            this.btnEditParam.TabIndex = 12;
            this.btnEditParam.Text = "Editar Parametro";
            this.btnEditParam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEditParam.UseVisualStyleBackColor = false;
            this.btnEditParam.Click += new System.EventHandler(this.btnEditParam_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelar.Image")));
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(36, 596);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(164, 34);
            this.btnCancelar.TabIndex = 14;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // mensagemDataGridView
            // 
            this.mensagemDataGridView.AllowUserToAddRows = false;
            this.mensagemDataGridView.AllowUserToDeleteRows = false;
            this.mensagemDataGridView.AllowUserToResizeColumns = false;
            this.mensagemDataGridView.AllowUserToResizeRows = false;
            this.mensagemDataGridView.AutoGenerateColumns = false;
            this.mensagemDataGridView.BackgroundColor = System.Drawing.Color.Teal;
            this.mensagemDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mensagemDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.mensagemDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.mensagemDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.mensagemDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.mensagemDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.DataAcao});
            this.mensagemDataGridView.DataSource = this.mensagemBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.mensagemDataGridView.DefaultCellStyle = dataGridViewCellStyle2;
            this.mensagemDataGridView.EnableHeadersVisualStyles = false;
            this.mensagemDataGridView.GridColor = System.Drawing.Color.White;
            this.mensagemDataGridView.Location = new System.Drawing.Point(10, 60);
            this.mensagemDataGridView.MultiSelect = false;
            this.mensagemDataGridView.Name = "mensagemDataGridView";
            this.mensagemDataGridView.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(1);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.mensagemDataGridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.mensagemDataGridView.RowHeadersVisible = false;
            this.mensagemDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.mensagemDataGridView.Size = new System.Drawing.Size(1079, 144);
            this.mensagemDataGridView.TabIndex = 15;
            this.mensagemDataGridView.SelectionChanged += new System.EventHandler(this.mensagemDataGridView_SelectionChanged);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn1.HeaderText = "Código";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Remetente";
            this.dataGridViewTextBoxColumn2.HeaderText = "Remetente";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 250;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Destinatario";
            this.dataGridViewTextBoxColumn3.HeaderText = "Destinatario";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 250;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Assunto";
            this.dataGridViewTextBoxColumn4.HeaderText = "Assunto";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 250;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "CorpoMensagem";
            this.dataGridViewTextBoxColumn5.HeaderText = "Mensagem";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "ParametroDeCriptografia";
            this.dataGridViewTextBoxColumn6.HeaderText = "Parametro";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // DataAcao
            // 
            this.DataAcao.DataPropertyName = "DataAcao";
            this.DataAcao.HeaderText = "Data";
            this.DataAcao.Name = "DataAcao";
            this.DataAcao.ReadOnly = true;
            // 
            // mensagemBindingSource
            // 
            this.mensagemBindingSource.DataSource = typeof(Decript.Email.Mensagem);
            // 
            // iDTextBox
            // 
            this.iDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mensagemBindingSource, "ID", true));
            this.iDTextBox.Location = new System.Drawing.Point(10, 39);
            this.iDTextBox.Name = "iDTextBox";
            this.iDTextBox.ReadOnly = true;
            this.iDTextBox.Size = new System.Drawing.Size(49, 20);
            this.iDTextBox.TabIndex = 17;
            // 
            // destinatarioTextBox
            // 
            this.destinatarioTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mensagemBindingSource, "Destinatario", true));
            this.destinatarioTextBox.Location = new System.Drawing.Point(65, 39);
            this.destinatarioTextBox.Name = "destinatarioTextBox";
            this.destinatarioTextBox.ReadOnly = true;
            this.destinatarioTextBox.Size = new System.Drawing.Size(238, 20);
            this.destinatarioTextBox.TabIndex = 19;
            // 
            // assuntoTextBox
            // 
            this.assuntoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mensagemBindingSource, "Assunto", true));
            this.assuntoTextBox.Location = new System.Drawing.Point(309, 39);
            this.assuntoTextBox.Name = "assuntoTextBox";
            this.assuntoTextBox.ReadOnly = true;
            this.assuntoTextBox.Size = new System.Drawing.Size(156, 20);
            this.assuntoTextBox.TabIndex = 20;
            // 
            // corpoMensagemTextBox
            // 
            this.corpoMensagemTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mensagemBindingSource, "CorpoMensagem", true));
            this.corpoMensagemTextBox.Location = new System.Drawing.Point(471, 39);
            this.corpoMensagemTextBox.Name = "corpoMensagemTextBox";
            this.corpoMensagemTextBox.ReadOnly = true;
            this.corpoMensagemTextBox.Size = new System.Drawing.Size(538, 20);
            this.corpoMensagemTextBox.TabIndex = 21;
            this.corpoMensagemTextBox.TextChanged += new System.EventHandler(this.corpoMensagemTextBox_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(792, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 25);
            this.label2.TabIndex = 22;
            this.label2.Text = "?";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnRenviarEmail
            // 
            this.btnRenviarEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnRenviarEmail.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRenviarEmail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRenviarEmail.FlatAppearance.BorderSize = 0;
            this.btnRenviarEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRenviarEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRenviarEmail.ForeColor = System.Drawing.Color.White;
            this.btnRenviarEmail.Image = ((System.Drawing.Image)(resources.GetObject("btnRenviarEmail.Image")));
            this.btnRenviarEmail.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRenviarEmail.Location = new System.Drawing.Point(710, 312);
            this.btnRenviarEmail.Name = "btnRenviarEmail";
            this.btnRenviarEmail.Size = new System.Drawing.Size(185, 34);
            this.btnRenviarEmail.TabIndex = 23;
            this.btnRenviarEmail.Text = "Renviar E-mail";
            this.btnRenviarEmail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRenviarEmail.UseVisualStyleBackColor = false;
            this.btnRenviarEmail.Click += new System.EventHandler(this.btnRenviarEmail_Click);
            // 
            // textoCriptografadoTextBox
            // 
            this.textoCriptografadoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tbltextosBindingSource, "TextoCriptografado", true));
            this.textoCriptografadoTextBox.Location = new System.Drawing.Point(8, 166);
            this.textoCriptografadoTextBox.Name = "textoCriptografadoTextBox";
            this.textoCriptografadoTextBox.ReadOnly = true;
            this.textoCriptografadoTextBox.Size = new System.Drawing.Size(413, 20);
            this.textoCriptografadoTextBox.TabIndex = 24;
            this.textoCriptografadoTextBox.TextChanged += new System.EventHandler(this.textoCriptografadoTextBox_TextChanged);
            // 
            // tbltextosBindingSource
            // 
            this.tbltextosBindingSource.DataSource = typeof(Decript.Email.tbltextos);
            // 
            // ricReferencia
            // 
            this.ricReferencia.BackColor = System.Drawing.Color.Black;
            this.ricReferencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ricReferencia.ForeColor = System.Drawing.Color.White;
            this.ricReferencia.Location = new System.Drawing.Point(516, 19);
            this.ricReferencia.Name = "ricReferencia";
            this.ricReferencia.Size = new System.Drawing.Size(572, 167);
            this.ricReferencia.TabIndex = 25;
            this.ricReferencia.Text = "";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.parametroTextBox);
            this.groupBox1.Controls.Add(this.tbltextosDataGridView);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.btnEnviar);
            this.groupBox1.Controls.Add(this.ricReferencia);
            this.groupBox1.Controls.Add(this.textoCriptografadoTextBox);
            this.groupBox1.Location = new System.Drawing.Point(36, 393);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1108, 197);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dados Criptografados mas não enviados";
            // 
            // parametroTextBox
            // 
            this.parametroTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tbltextosBindingSource, "Parametro", true));
            this.parametroTextBox.Location = new System.Drawing.Point(427, 166);
            this.parametroTextBox.Name = "parametroTextBox";
            this.parametroTextBox.ReadOnly = true;
            this.parametroTextBox.Size = new System.Drawing.Size(83, 20);
            this.parametroTextBox.TabIndex = 28;
            // 
            // tbltextosDataGridView
            // 
            this.tbltextosDataGridView.AllowUserToAddRows = false;
            this.tbltextosDataGridView.AllowUserToDeleteRows = false;
            this.tbltextosDataGridView.AllowUserToResizeRows = false;
            this.tbltextosDataGridView.AutoGenerateColumns = false;
            this.tbltextosDataGridView.BackgroundColor = System.Drawing.Color.Teal;
            this.tbltextosDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbltextosDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tbltextosDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tbltextosDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.tbltextosDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tbltextosDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn7,
            this.Parametro,
            this.dataGridViewTextBoxColumn9});
            this.tbltextosDataGridView.DataSource = this.tbltextosBindingSource;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.tbltextosDataGridView.DefaultCellStyle = dataGridViewCellStyle5;
            this.tbltextosDataGridView.EnableHeadersVisualStyles = false;
            this.tbltextosDataGridView.Location = new System.Drawing.Point(8, 58);
            this.tbltextosDataGridView.Name = "tbltextosDataGridView";
            this.tbltextosDataGridView.ReadOnly = true;
            this.tbltextosDataGridView.RowHeadersVisible = false;
            this.tbltextosDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tbltextosDataGridView.Size = new System.Drawing.Size(502, 102);
            this.tbltextosDataGridView.TabIndex = 27;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn7.HeaderText = "ID";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Width = 50;
            // 
            // Parametro
            // 
            this.Parametro.DataPropertyName = "Parametro";
            this.Parametro.HeaderText = "Parametro";
            this.Parametro.Name = "Parametro";
            this.Parametro.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "TextoCriptografado";
            this.dataGridViewTextBoxColumn9.HeaderText = "TextoCriptografado";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 350;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(325, 19);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(185, 34);
            this.button1.TabIndex = 27;
            this.button1.Text = "Descriptografar";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnEnviar
            // 
            this.btnEnviar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnEnviar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEnviar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviar.FlatAppearance.BorderSize = 0;
            this.btnEnviar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviar.ForeColor = System.Drawing.Color.White;
            this.btnEnviar.Image = ((System.Drawing.Image)(resources.GetObject("btnEnviar.Image")));
            this.btnEnviar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnviar.Location = new System.Drawing.Point(8, 19);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(156, 34);
            this.btnEnviar.TabIndex = 26;
            this.btnEnviar.Text = "Enviar E-mail";
            this.btnEnviar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEnviar.UseVisualStyleBackColor = false;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.parametroDeCriptografiaTextBox);
            this.groupBox2.Controls.Add(this.mensagemDataGridView);
            this.groupBox2.Controls.Add(this.btnDescriptografar);
            this.groupBox2.Controls.Add(this.btnRenviarEmail);
            this.groupBox2.Controls.Add(this.richCriptografado);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.btnColar);
            this.groupBox2.Controls.Add(corpoMensagemLabel);
            this.groupBox2.Controls.Add(this.btnEditParam);
            this.groupBox2.Controls.Add(this.corpoMensagemTextBox);
            this.groupBox2.Controls.Add(this.txtParametro);
            this.groupBox2.Controls.Add(assuntoLabel);
            this.groupBox2.Controls.Add(this.iDTextBox);
            this.groupBox2.Controls.Add(this.assuntoTextBox);
            this.groupBox2.Controls.Add(iDLabel);
            this.groupBox2.Controls.Add(destinatarioLabel);
            this.groupBox2.Controls.Add(this.destinatarioTextBox);
            this.groupBox2.Location = new System.Drawing.Point(37, 35);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1099, 352);
            this.groupBox2.TabIndex = 27;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "E-mails Enviados  - Dados Criptografados Salvos";
            // 
            // parametroDeCriptografiaTextBox
            // 
            this.parametroDeCriptografiaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mensagemBindingSource, "ParametroDeCriptografia", true));
            this.parametroDeCriptografiaTextBox.Location = new System.Drawing.Point(1015, 39);
            this.parametroDeCriptografiaTextBox.Name = "parametroDeCriptografiaTextBox";
            this.parametroDeCriptografiaTextBox.ReadOnly = true;
            this.parametroDeCriptografiaTextBox.Size = new System.Drawing.Size(72, 20);
            this.parametroDeCriptografiaTextBox.TabIndex = 24;
            // 
            // frmDescriptaografar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(1168, 644);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmDescriptaografar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Arquivo Criptografado";
            this.Load += new System.EventHandler(this.frmDescriptaografar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mensagemDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mensagemBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbltextosBindingSource)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbltextosDataGridView)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDescriptografar;
        private System.Windows.Forms.RichTextBox richCriptografado;
        private System.Windows.Forms.Button btnColar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtParametro;
        private System.Windows.Forms.Button btnEditParam;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.BindingSource mensagemBindingSource;
        private System.Windows.Forms.DataGridView mensagemDataGridView;
        private System.Windows.Forms.TextBox iDTextBox;
        private System.Windows.Forms.TextBox destinatarioTextBox;
        private System.Windows.Forms.TextBox assuntoTextBox;
        private System.Windows.Forms.TextBox corpoMensagemTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataAcao;
        private System.Windows.Forms.Button btnRenviarEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.TextBox textoCriptografadoTextBox;
        private System.Windows.Forms.RichTextBox ricReferencia;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView tbltextosDataGridView;
        private System.Windows.Forms.BindingSource tbltextosBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Parametro;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.TextBox parametroDeCriptografiaTextBox;
        private System.Windows.Forms.TextBox parametroTextBox;
    }
}