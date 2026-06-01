namespace DecriptString
{
    partial class FrmPrincipal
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
            System.Windows.Forms.Button btnCriptografar;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            this.menuVertical = new System.Windows.Forms.Panel();
            this.painelDesligar = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.painelBancoDeDados = new System.Windows.Forms.Panel();
            this.btnRestore = new System.Windows.Forms.Button();
            this.bntBackup = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnSobre = new System.Windows.Forms.Button();
            this.btnCadUsuario = new System.Windows.Forms.Button();
            this.btnBancoDeDados = new System.Windows.Forms.Button();
            this.btnDescriptografar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.barraTitulo = new System.Windows.Forms.Panel();
            this.btnMinimizar = new System.Windows.Forms.PictureBox();
            this.btnRestaurar = new System.Windows.Forms.PictureBox();
            this.btnMaximizar = new System.Windows.Forms.PictureBox();
            this.btnFechar = new System.Windows.Forms.PictureBox();
            this.fechaMenu = new System.Windows.Forms.PictureBox();
            this.PainelCentral = new System.Windows.Forms.Panel();
            btnCriptografar = new System.Windows.Forms.Button();
            this.menuVertical.SuspendLayout();
            this.painelDesligar.SuspendLayout();
            this.painelBancoDeDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.barraTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnMinimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRestaurar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMaximizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFechar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fechaMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCriptografar
            // 
            btnCriptografar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCriptografar.FlatAppearance.BorderSize = 0;
            btnCriptografar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(82)))), ((int)(((byte)(200)))));
            btnCriptografar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCriptografar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnCriptografar.ForeColor = System.Drawing.Color.White;
            btnCriptografar.Image = ((System.Drawing.Image)(resources.GetObject("btnCriptografar.Image")));
            btnCriptografar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnCriptografar.Location = new System.Drawing.Point(7, 99);
            btnCriptografar.Name = "btnCriptografar";
            btnCriptografar.Size = new System.Drawing.Size(250, 55);
            btnCriptografar.TabIndex = 1;
            btnCriptografar.Text = "Criptografar";
            btnCriptografar.UseVisualStyleBackColor = true;
            btnCriptografar.Click += new System.EventHandler(this.btnCriptografar_Click);
            // 
            // menuVertical
            // 
            this.menuVertical.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(20)))));
            this.menuVertical.Controls.Add(this.painelDesligar);
            this.menuVertical.Controls.Add(this.painelBancoDeDados);
            this.menuVertical.Controls.Add(this.btnMenu);
            this.menuVertical.Controls.Add(this.btnSobre);
            this.menuVertical.Controls.Add(this.btnCadUsuario);
            this.menuVertical.Controls.Add(this.btnBancoDeDados);
            this.menuVertical.Controls.Add(this.btnDescriptografar);
            this.menuVertical.Controls.Add(btnCriptografar);
            this.menuVertical.Controls.Add(this.pictureBox1);
            this.menuVertical.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuVertical.Location = new System.Drawing.Point(0, 0);
            this.menuVertical.Name = "menuVertical";
            this.menuVertical.Size = new System.Drawing.Size(260, 700);
            this.menuVertical.TabIndex = 1;
            // 
            // painelDesligar
            // 
            this.painelDesligar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.painelDesligar.Controls.Add(this.btnCancel);
            this.painelDesligar.Controls.Add(this.btnSair);
            this.painelDesligar.Location = new System.Drawing.Point(9, 600);
            this.painelDesligar.Name = "painelDesligar";
            this.painelDesligar.Size = new System.Drawing.Size(135, 58);
            this.painelDesligar.TabIndex = 4;
            this.painelDesligar.Visible = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Blue;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(3, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(125, 26);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.Red;
            this.btnSair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSair.FlatAppearance.BorderSize = 0;
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.ForeColor = System.Drawing.Color.White;
            this.btnSair.Location = new System.Drawing.Point(3, 29);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(125, 26);
            this.btnSair.TabIndex = 0;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // painelBancoDeDados
            // 
            this.painelBancoDeDados.Controls.Add(this.btnRestore);
            this.painelBancoDeDados.Controls.Add(this.bntBackup);
            this.painelBancoDeDados.Location = new System.Drawing.Point(60, 282);
            this.painelBancoDeDados.Name = "painelBancoDeDados";
            this.painelBancoDeDados.Size = new System.Drawing.Size(200, 1);
            this.painelBancoDeDados.TabIndex = 3;
            // 
            // btnRestore
            // 
            this.btnRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestore.FlatAppearance.BorderSize = 0;
            this.btnRestore.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Yellow;
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestore.ForeColor = System.Drawing.Color.White;
            this.btnRestore.Image = ((System.Drawing.Image)(resources.GetObject("btnRestore.Image")));
            this.btnRestore.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRestore.Location = new System.Drawing.Point(3, 64);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(197, 55);
            this.btnRestore.TabIndex = 2;
            this.btnRestore.Text = "Restore";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // bntBackup
            // 
            this.bntBackup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bntBackup.FlatAppearance.BorderSize = 0;
            this.bntBackup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Yellow;
            this.bntBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntBackup.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntBackup.ForeColor = System.Drawing.Color.White;
            this.bntBackup.Image = ((System.Drawing.Image)(resources.GetObject("bntBackup.Image")));
            this.bntBackup.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bntBackup.Location = new System.Drawing.Point(3, 3);
            this.bntBackup.Name = "bntBackup";
            this.bntBackup.Size = new System.Drawing.Size(197, 55);
            this.bntBackup.TabIndex = 2;
            this.bntBackup.Text = "Backup";
            this.bntBackup.UseVisualStyleBackColor = true;
            this.bntBackup.Click += new System.EventHandler(this.bntBackup_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(20)))));
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(82)))), ((int)(((byte)(200)))));
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenu.ForeColor = System.Drawing.Color.Yellow;
            this.btnMenu.Image = ((System.Drawing.Image)(resources.GetObject("btnMenu.Image")));
            this.btnMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenu.Location = new System.Drawing.Point(9, 661);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(250, 38);
            this.btnMenu.TabIndex = 1;
            this.btnMenu.Text = "Sair do Sistema";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnSobre
            // 
            this.btnSobre.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSobre.FlatAppearance.BorderSize = 0;
            this.btnSobre.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(82)))), ((int)(((byte)(200)))));
            this.btnSobre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSobre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSobre.ForeColor = System.Drawing.Color.White;
            this.btnSobre.Image = ((System.Drawing.Image)(resources.GetObject("btnSobre.Image")));
            this.btnSobre.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSobre.Location = new System.Drawing.Point(4, 346);
            this.btnSobre.Name = "btnSobre";
            this.btnSobre.Size = new System.Drawing.Size(250, 55);
            this.btnSobre.TabIndex = 1;
            this.btnSobre.Text = "Sobre";
            this.btnSobre.UseVisualStyleBackColor = true;
            this.btnSobre.Click += new System.EventHandler(this.btnSobre_Click);
            // 
            // btnCadUsuario
            // 
            this.btnCadUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCadUsuario.FlatAppearance.BorderSize = 0;
            this.btnCadUsuario.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(82)))), ((int)(((byte)(200)))));
            this.btnCadUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCadUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadUsuario.ForeColor = System.Drawing.Color.White;
            this.btnCadUsuario.Image = ((System.Drawing.Image)(resources.GetObject("btnCadUsuario.Image")));
            this.btnCadUsuario.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCadUsuario.Location = new System.Drawing.Point(7, 282);
            this.btnCadUsuario.Name = "btnCadUsuario";
            this.btnCadUsuario.Size = new System.Drawing.Size(250, 55);
            this.btnCadUsuario.TabIndex = 1;
            this.btnCadUsuario.Text = "Cadastrar Usuarios";
            this.btnCadUsuario.UseVisualStyleBackColor = true;
            this.btnCadUsuario.Click += new System.EventHandler(this.btnCadUsuario_Click);
            // 
            // btnBancoDeDados
            // 
            this.btnBancoDeDados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBancoDeDados.FlatAppearance.BorderSize = 0;
            this.btnBancoDeDados.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Yellow;
            this.btnBancoDeDados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBancoDeDados.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBancoDeDados.ForeColor = System.Drawing.Color.White;
            this.btnBancoDeDados.Image = ((System.Drawing.Image)(resources.GetObject("btnBancoDeDados.Image")));
            this.btnBancoDeDados.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBancoDeDados.Location = new System.Drawing.Point(7, 221);
            this.btnBancoDeDados.Name = "btnBancoDeDados";
            this.btnBancoDeDados.Size = new System.Drawing.Size(250, 55);
            this.btnBancoDeDados.TabIndex = 1;
            this.btnBancoDeDados.Text = "Banco de Dados";
            this.btnBancoDeDados.UseVisualStyleBackColor = true;
            this.btnBancoDeDados.Click += new System.EventHandler(this.btnBancoDeDados_Click);
            // 
            // btnDescriptografar
            // 
            this.btnDescriptografar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDescriptografar.FlatAppearance.BorderSize = 0;
            this.btnDescriptografar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(82)))), ((int)(((byte)(200)))));
            this.btnDescriptografar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDescriptografar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDescriptografar.ForeColor = System.Drawing.Color.White;
            this.btnDescriptografar.Image = ((System.Drawing.Image)(resources.GetObject("btnDescriptografar.Image")));
            this.btnDescriptografar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDescriptografar.Location = new System.Drawing.Point(7, 160);
            this.btnDescriptografar.Name = "btnDescriptografar";
            this.btnDescriptografar.Size = new System.Drawing.Size(250, 55);
            this.btnDescriptografar.TabIndex = 1;
            this.btnDescriptografar.Text = "DesCriptografar";
            this.btnDescriptografar.UseVisualStyleBackColor = true;
            this.btnDescriptografar.Click += new System.EventHandler(this.btnDescriptografar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(260, 70);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // barraTitulo
            // 
            this.barraTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(82)))), ((int)(((byte)(200)))));
            this.barraTitulo.Controls.Add(this.btnMinimizar);
            this.barraTitulo.Controls.Add(this.btnRestaurar);
            this.barraTitulo.Controls.Add(this.btnMaximizar);
            this.barraTitulo.Controls.Add(this.btnFechar);
            this.barraTitulo.Controls.Add(this.fechaMenu);
            this.barraTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraTitulo.Location = new System.Drawing.Point(260, 0);
            this.barraTitulo.Name = "barraTitulo";
            this.barraTitulo.Size = new System.Drawing.Size(1100, 50);
            this.barraTitulo.TabIndex = 2;
            this.barraTitulo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.barraTitulo_MouseDown);
            // 
            // btnMinimizar
            // 
            this.btnMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimizar.Image = ((System.Drawing.Image)(resources.GetObject("btnMinimizar.Image")));
            this.btnMinimizar.Location = new System.Drawing.Point(1025, 3);
            this.btnMinimizar.Name = "btnMinimizar";
            this.btnMinimizar.Size = new System.Drawing.Size(20, 20);
            this.btnMinimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnMinimizar.TabIndex = 4;
            this.btnMinimizar.TabStop = false;
            this.btnMinimizar.Click += new System.EventHandler(this.btnMinimizar_Click);
            // 
            // btnRestaurar
            // 
            this.btnRestaurar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRestaurar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestaurar.Image = ((System.Drawing.Image)(resources.GetObject("btnRestaurar.Image")));
            this.btnRestaurar.Location = new System.Drawing.Point(1051, 3);
            this.btnRestaurar.Name = "btnRestaurar";
            this.btnRestaurar.Size = new System.Drawing.Size(20, 20);
            this.btnRestaurar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnRestaurar.TabIndex = 4;
            this.btnRestaurar.TabStop = false;
            this.btnRestaurar.Visible = false;
            this.btnRestaurar.Click += new System.EventHandler(this.btnRestaurar_Click);
            // 
            // btnMaximizar
            // 
            this.btnMaximizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaximizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaximizar.Image = ((System.Drawing.Image)(resources.GetObject("btnMaximizar.Image")));
            this.btnMaximizar.Location = new System.Drawing.Point(1051, 3);
            this.btnMaximizar.Name = "btnMaximizar";
            this.btnMaximizar.Size = new System.Drawing.Size(20, 20);
            this.btnMaximizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnMaximizar.TabIndex = 4;
            this.btnMaximizar.TabStop = false;
            this.btnMaximizar.Click += new System.EventHandler(this.btnMaximizar_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.Image = ((System.Drawing.Image)(resources.GetObject("btnFechar.Image")));
            this.btnFechar.Location = new System.Drawing.Point(1077, 3);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(20, 20);
            this.btnFechar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnFechar.TabIndex = 4;
            this.btnFechar.TabStop = false;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // fechaMenu
            // 
            this.fechaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fechaMenu.Image = global::DecriptString.Properties.Resources.Mobile_Menu_Icon1;
            this.fechaMenu.Location = new System.Drawing.Point(6, -3);
            this.fechaMenu.Name = "fechaMenu";
            this.fechaMenu.Size = new System.Drawing.Size(39, 55);
            this.fechaMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.fechaMenu.TabIndex = 3;
            this.fechaMenu.TabStop = false;
            this.fechaMenu.Click += new System.EventHandler(this.fechaMenu_Click);
            // 
            // PainelCentral
            // 
            this.PainelCentral.BackColor = System.Drawing.Color.Teal;
            this.PainelCentral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PainelCentral.Location = new System.Drawing.Point(260, 50);
            this.PainelCentral.Name = "PainelCentral";
            this.PainelCentral.Size = new System.Drawing.Size(1100, 650);
            this.PainelCentral.TabIndex = 3;
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1360, 700);
            this.Controls.Add(this.PainelCentral);
            this.Controls.Add(this.barraTitulo);
            this.Controls.Add(this.menuVertical);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmPrincipal";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuVertical.ResumeLayout(false);
            this.painelDesligar.ResumeLayout(false);
            this.painelBancoDeDados.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.barraTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnMinimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRestaurar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnMaximizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFechar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fechaMenu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel menuVertical;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel barraTitulo;
        private System.Windows.Forms.PictureBox fechaMenu;
        private System.Windows.Forms.Button btnBancoDeDados;
        private System.Windows.Forms.Button btnDescriptografar;
        private System.Windows.Forms.Panel painelBancoDeDados;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button bntBackup;
        private System.Windows.Forms.PictureBox btnMinimizar;
        private System.Windows.Forms.PictureBox btnRestaurar;
        private System.Windows.Forms.PictureBox btnMaximizar;
        private System.Windows.Forms.PictureBox btnFechar;
        private System.Windows.Forms.Panel PainelCentral;
        private System.Windows.Forms.Button btnSobre;
        private System.Windows.Forms.Button btnCadUsuario;
        private System.Windows.Forms.Panel painelDesligar;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnMenu;
    }
}