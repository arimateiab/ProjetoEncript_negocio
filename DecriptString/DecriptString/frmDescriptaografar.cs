using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CriptString;
using Decript.Email;
using RegraNegocio;

namespace DecriptString
{
    public partial class frmDescriptaografar : Form
    {
        public tbltextos textos { get; set; }

        public Mensagem mensagemSelecionada { get; set; }
        public frmDescriptaografar()
        {
            InitializeComponent();
        }

        private void btnDescriptografar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(richCriptografado.Text))
            {
                string mensagem = CriptografandoString.Descriptografar(richCriptografado.Text, parametroDeCriptografiaTextBox.Text);
                FrmDescriptografado fdcp = new FrmDescriptografado(mensagem);
                fdcp.ShowDialog();
                if (fdcp.DialogResult != DialogResult.Cancel)
                {
                    Close();
                }
            }
            else
            {
                MessageBox.Show("Sem texto para essa operação");
            }

        }

        private tbltextosColecao ColecaoTexto()
        {
            tbltextosColecao colecao = new tbltextosColecao();
            foreach (DataRow linha in new Crud().TextosPuros().Rows)
            {
                tbltextos text = new tbltextos();
                text.ID = (int) linha["TextoID"];
                text.Parametro = (string) linha["Parametro"];
                text.TextoCriptografado = (string) linha["TextoCriptografado"];

                colecao.Add(text);
            }

            return colecao;
        }

        private void frmDescriptaografar_Load(object sender, EventArgs e)
        {
            Crud crud = new Crud();
            mensagemBindingSource.DataSource = crud.MensagensSalvas();
            tbltextosBindingSource.DataSource = ColecaoTexto();

            txtParametro.BackColor = Color.Yellow;
            txtParametro.ForeColor = Color.DarkRed;
            btnEditParam.BackColor = Color.OrangeRed;
            btnEditParam.ForeColor = Color.White;

            if (string.IsNullOrEmpty(AreaDeTransferencia.ArquivoTemporario))
            {
                btnColar.Enabled = false;
            }
            else
            {
                btnColar.Enabled = true;
            }
        }

        private void btnColar_Click(object sender, EventArgs e)
        {
            richCriptografado.Text = AreaDeTransferencia.ArquivoTemporario;
        }

        private void btnEditParam_Click(object sender, EventArgs e)
        {
            if (btnEditParam.Text == "Editar Parametro")
            {
                txtParametro.BackColor = Color.WhiteSmoke;
                txtParametro.ForeColor = Color.Black;
                btnEditParam.BackColor = Color.Yellow;
                btnEditParam.ForeColor = Color.Red;
                btnEditParam.Text = "Gravar".ToUpper();
                richCriptografado.ReadOnly = true;
                txtParametro.ReadOnly = false;

                btnColar.Enabled = false;
                btnDescriptografar.Enabled = false;
            }
            else if (btnEditParam.Text == "Gravar".ToUpper())
            {
                txtParametro.BackColor = Color.Yellow;
                txtParametro.ForeColor = Color.DarkRed;
                btnEditParam.BackColor = Color.OrangeRed;
                btnEditParam.ForeColor = Color.White;
                btnEditParam.Text = "Editar Parametro";
                richCriptografado.ReadOnly = false;
                txtParametro.ReadOnly = true;

                btnColar.Enabled = true;
                btnDescriptografar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mensagemDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    Mensagem mensagemSelecionada = new Mensagem();
            //    mensagemSelecionada = mensagemDataGridView.SelectedRows[0].DataBoundItem as Mensagem;
            //        StreamReader streamReader = new StreamReader(mensagemSelecionada.CorpoMensagem);
            //        string textoCriptografado;
            //        while ((textoCriptografado = streamReader.ReadLine()) != null)
            //        {
            //            richCriptografado.Text += textoCriptografado;
            //        }

            //        streamReader.Close();
            //}
            //catch (Exception exception)
            //{
            //    Console.WriteLine(exception);
            //}
        }

        private void corpoMensagemTextBox_TextChanged(object sender, EventArgs e)
        {
            
            try
            {
                if (mensagemDataGridView.Rows.Count < 0)
                {
                    MessageBox.Show("Não há registor na tabela");
                    return;
                }
                StreamReader streamReader = new StreamReader(corpoMensagemTextBox.Text);
                string textoCriptografado;
                while ((textoCriptografado = streamReader.ReadLine()) != null)
                {
                    richCriptografado.Text = textoCriptografado;
                }
                streamReader.Close();
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "O campo de texto serve como parâmetro de configuração.\n\rCaso queira alterar esse parâmetro clique [Editar Prâmetro]\n\rInsira um novo valor e depois clique em [Gravar]\n\n\n\rObservção:\n\n\r para descriptografar será necessário guardar esse novo valor\n\rcaso contrário não será possivel concluir o processo!!", "Parâmetro de configuração", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRenviarEmail_Click(object sender, EventArgs e)
        {
            FrmEnviarEmail frmEnviarEmail = new FrmEnviarEmail();
            frmEnviarEmail.MensagemCriptografada = richCriptografado.Text;
            frmEnviarEmail.Parametro = txtParametro.Text;
            frmEnviarEmail.VerificarDadosExistentes = 1;
            frmEnviarEmail.ShowDialog();
        }

        private void textoCriptografadoTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (tbltextosDataGridView.Rows.Count < 0)
                {
                    MessageBox.Show("Não há registor na tabela");
                    return;
                }
                StreamReader streamReader = new StreamReader(textoCriptografadoTextBox.Text);
                string textoCriptografado;
                while ((textoCriptografado = streamReader.ReadLine()) != null)
                {
                    ricReferencia.Text = textoCriptografado;
                }

                streamReader.Close();
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (tbltextosDataGridView.Rows.Count < 0)
            {
                MessageBox.Show("Não existe nenhuma linha selecionada");
                return;
            }
            textos = tbltextosDataGridView.SelectedRows[0].DataBoundItem as tbltextos;

            FrmEnviarEmail frmEnviarEmail = new FrmEnviarEmail();
            frmEnviarEmail.MensagemCriptografada = ricReferencia.Text;
            frmEnviarEmail.Parametro = textos.Parametro;
            frmEnviarEmail.VerificarDadosExistentes = 0;
            frmEnviarEmail.ShowDialog();


            if (frmEnviarEmail.Controle == "Sim")
            {
                int codigo = textos.ID;
                Crud crud = new Crud();
                crud.ExcluirTextoPuro(codigo);
                tbltextosBindingSource.DataSource = ColecaoTexto();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(ricReferencia.Text))
            {
                string mensagem = CriptografandoString.Descriptografar(ricReferencia.Text, parametroTextBox.Text);
                FrmDescriptografado fdcp = new FrmDescriptografado(mensagem);
                fdcp.ShowDialog();
                if (fdcp.DialogResult != DialogResult.Cancel)
                {
                    Close();
                }
            }
            else
            {
                MessageBox.Show("Sem texto para essa operação");
            }
        }
    }
}
