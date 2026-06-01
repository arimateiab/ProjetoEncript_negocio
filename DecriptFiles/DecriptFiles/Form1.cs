
using System.IO;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace DecriptFiles
{
    public partial class frmManipulando : Form
    {
        public string Key { get; }
        public frmManipulando()
        {
            InitializeComponent();
            Key = GeneratyKey();
        }

        private string GeneratyKey()
        {
            var desCryptor = (DESCryptoServiceProvider)DES.Create();

            return Encoding.ASCII.GetString(desCryptor.Key);
        }

        private void btnOrig_Click(object sender, System.EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.ShowDialog();
            txtOrigin.Text = open.FileName;
        }

        private void btnDesti_Click(object sender, System.EventArgs e)
        {
            SaveFileDialog salvar = new SaveFileDialog();
            salvar.ShowDialog();

            txtDetinCripit.Text = salvar.FileName;
        }

        private void btnCript_Click(object sender, System.EventArgs e)
        {
            Encript(txtOrigin.Text, txtDetinCripit.Text, Key);

        }

        private void Encript(string input, string output, string strHash)
        {
            FileStream inStream, outStream;
            TripleDESCryptoServiceProvider tdc = new TripleDESCryptoServiceProvider();
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();

            byte[] byteHash, byteTexto;


            //usando as stream
            inStream = new FileStream(input, FileMode.Open, FileAccess.Read);
            outStream = new FileStream(output, FileMode.OpenOrCreate, FileAccess.Write);


            //usando o array de bytes
            byteHash = md5.ComputeHash(Encoding.ASCII.GetBytes(strHash));
            byteTexto = File.ReadAllBytes(input);

            md5.Clear();

            tdc.Key = byteHash;
            tdc.Mode = CipherMode.ECB;

            var cryStream = new CryptoStream(outStream, tdc.CreateEncryptor(), CryptoStreamMode.Write);

            long position = 0;
            var comprimento = inStream.Length;

            while (position < comprimento)
            {
                var byteRead = inStream.Read(byteTexto, 0, byteTexto.Length);
                position += byteRead;

                cryStream.Write(byteTexto, 0, byteRead);
            }
            inStream.Close();
            outStream.Close();
        }

        private void btnOrigCrip_Click(object sender, System.EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.ShowDialog();
            txtOriginCript.Text = abrir.FileName;
        }

        private void btnDestiDescript_Click(object sender, System.EventArgs e)
        {
            SaveFileDialog salvar = new SaveFileDialog();
            salvar.ShowDialog();
            txtDestinDescripit.Text = salvar.FileName;
        }

        private void btnDecritp_Click(object sender, System.EventArgs e)
        {
            Decript(txtOriginCript.Text, txtDestinDescripit.Text, Key);
        }

        private void Decript(string input, string output, string strHash)
        {
            FileStream inStream, outStream;
            CryptoStream cryStream;
            TripleDESCryptoServiceProvider tdc = new TripleDESCryptoServiceProvider();
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();

            byte[] byteHash, byteTexto;


            //usando as stream
            inStream = new FileStream(input, FileMode.Open, FileAccess.Read);
            outStream = new FileStream(output, FileMode.OpenOrCreate, FileAccess.Write);


            //usando o array de bytes
            byteHash = md5.ComputeHash(Encoding.ASCII.GetBytes(strHash));
            byteTexto = File.ReadAllBytes(input);

            md5.Clear();

            tdc.Key = byteHash;
            tdc.Mode = CipherMode.ECB;

            cryStream = new CryptoStream(outStream, tdc.CreateDecryptor(), CryptoStreamMode.Write);

            long position = 0;
            var lenght = inStream.Length;

            while (position < lenght)
            {
                var byteRead = inStream.Read(byteTexto, 0, byteTexto.Length);
                position += byteRead;

                cryStream.Write(byteTexto, 0, byteRead);
            }
            inStream.Close();
            outStream.Close();
        }

        private void frmManipulando_Load(object sender, System.EventArgs e)
        {
            lblKey.Text = Key;
        }
    }
}
