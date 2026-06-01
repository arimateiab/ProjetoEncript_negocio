using System.Data.SqlServerCe;
using System.IO;
using System.Windows.Forms;

namespace BancoDeDados
{
    public class Conexao
    {
        public void CirarBaseDeDados()
        {
            if (!File.Exists(Application.StartupPath + "\\teste.SDF"))
            {
                SqlCeEngine motor = new SqlCeEngine("Data Source="+Application.StartupPath + "\\teste.SDF");
                motor.CreateDatabase();
            }
            
        }
    }
}
