using System;
using System.IO;
using System.Windows.Forms;

namespace DecriptString
{
    static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                string teste = Application.StartupPath + @"\teste.txt";
                File.Create(teste).Close();
                File.Delete(teste);

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FrmLogar());
            }
            catch (Exception e)
            {
                MessageBox.Show("Aplicação precisa de execução administtrativa");
                Application.ExitThread();
                Application.Exit();
            }
        }

    }
}
