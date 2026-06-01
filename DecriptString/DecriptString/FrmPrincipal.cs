using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DecriptString
{
    public partial class FrmPrincipal : Form
    {

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FecharMenuDesligar()
        {
            if (painelDesligar.Visible)
            {
                painelDesligar.Visible = false;
            }
        }

        //FECHANDO MENU DE BANCO DE DADOS
        private void FechandoPainelBanco()
        {
            if (painelBancoDeDados.Height == 125)
            {
                painelBancoDeDados.Height = 1;
            }
        }

        private void fechaMenu_Click(object sender, EventArgs e)
        {
            if (menuVertical.Width == 260)
            {
                menuVertical.Width = 55;
            }
            else
            {
                menuVertical.Width = 260;
            }
            FechandoPainelBanco();
        }

        private void btnBancoDeDados_Click(object sender, EventArgs e)
        {
            if (painelBancoDeDados.Height == 1)
            {
                painelBancoDeDados.Height = 125;
            }
            else
            {
                painelBancoDeDados.Height = 1;
            }
            if (menuVertical.Width == 55)
            {
                menuVertical.Width = 260;
            }
            FecharMenuDesligar();
        }

        private void bntBackup_Click(object sender, EventArgs e)
        {
            FechandoPainelBanco();
            menuVertical.Width = 55;
            try
            {
                string caminhoBackup = @"C:\ProgramData\Backup_Decript";
                if (!Directory.Exists(caminhoBackup))
                {
                    Directory.CreateDirectory(caminhoBackup);
                }

                string DataHora = DateTime.Now.Date.ToString("d").Replace("/", "") + DateTime.Now.ToShortTimeString().Replace(":", "");

                Task.Run(() => File.Copy(Application.StartupPath + @"\DBCRIPTOGRAFIA.sdf", caminhoBackup + @"\DBCRIPTOGRAFIA-" + DataHora + ".bkp"));
                MessageBox.Show("Backup realizado com sucesso!");
            }
            catch (Exception exception)
            {
                MessageBox.Show("Não foi possível realizar o backup!\n\t\r" + exception.Message);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            FechandoPainelBanco();
            menuVertical.Width = 55;
            try
            {
                string caminhoBackup = "";
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.InitialDirectory = @"C:\ProgramData\Backup_Decript";
                openFileDialog.DefaultExt = ".bkp";
                openFileDialog.Filter = "Arquivos de Backup | *.bkp";
                openFileDialog.Title = "Restaurando Beckup";
                openFileDialog.ShowDialog();

                if (!string.IsNullOrEmpty(openFileDialog.FileName))
                {
                    caminhoBackup = openFileDialog.FileName;
                }

                if (File.Exists(Application.StartupPath + @"\DBCRIPTOGRAFIA-OLD.sdf"))
                {
                    File.Delete(Application.StartupPath + @"\DBCRIPTOGRAFIA-OLD.sdf");
                }
                File.Move(Application.StartupPath + @"\DBCRIPTOGRAFIA.sdf", Application.StartupPath + @"\DBCRIPTOGRAFIA-OLD.sdf");
                File.Delete(Application.StartupPath + @"\DBCRIPTOGRAFIA.sdf");
                Task.Run(() => File.Copy(caminhoBackup, Application.StartupPath + @"\DBCRIPTOGRAFIA.sdf"));
                MessageBox.Show("Backup Restaurado com sucesso!");
            }
            catch (Exception exception)
            {
                MessageBox.Show("Não foi possível realizar o restauro do banco de dados!\n\t\r" + exception.Message);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Deseja sair?\t\nQualquer Alteração não salva será perdia",
                "Aviso de Sistema", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (DialogResult == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            btnMaximizar.Visible = false;
            btnRestaurar.Visible = true;
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
            btnMaximizar.Visible = true;
            btnRestaurar.Visible = false;
        }

        private void AbrirFromNoPainel(object formFilho)
        {
            if (PainelCentral.Controls.Count > 0)
            {
                PainelCentral.Controls.RemoveAt(0);
            }
            Form fh = formFilho as Form;
            fh.TopLevel = false;
            fh.FormBorderStyle = FormBorderStyle.None;
            fh.Dock = DockStyle.Fill;
            fh.StartPosition = FormStartPosition.CenterScreen;
            PainelCentral.Controls.Add(fh);
            PainelCentral.Tag = fh;
            fh.Show();
        }

        private void btnEmail_Click(object sender, EventArgs e)
        {
            AbrirFromNoPainel(new FrmCadastrarEmail());
            menuVertical.Width = 55;
            if (painelDesligar.Visible)
            {
                painelDesligar.Visible = false;
            }
            FechandoPainelBanco();
        }

        private void btnCriptografar_Click(object sender, EventArgs e)
        {
            AbrirFromNoPainel(new frmCriptografar());
            menuVertical.Width = 55;
            FecharMenuDesligar();
            FechandoPainelBanco();
        }

        private void btnDescriptografar_Click(object sender, EventArgs e)
        {
            AbrirFromNoPainel(new frmDescriptaografar());
            menuVertical.Width = 55;
            FecharMenuDesligar();
            FechandoPainelBanco();
        }

        private void btnSobre_Click(object sender, EventArgs e)
        {
            AbrirFromNoPainel(new frmSobre());
            menuVertical.Width = 55;
            FechandoPainelBanco();
        }

        private void barraTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnCadUsuario_Click(object sender, EventArgs e)
        {
            AbrirFromNoPainel(new FrmCadastrarUsuario());
            menuVertical.Width = 55;
            FecharMenuDesligar();
            FechandoPainelBanco();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            FecharMenuDesligar();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (menuVertical.Width == 55)
            {
                menuVertical.Width = 260;
            }

            if (painelDesligar.Visible)
            {
                painelDesligar.Visible = false;
            }
            else
            {
                painelDesligar.Visible = true;
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            FecharMenuDesligar();
            btnFechar_Click( sender,  e);
        }
    }
}
