using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;

namespace FbFirbird
{
     public class FbFirebird
    {
        public string ConnStr { get; set; }
        public string ArquivoDeConfiguracao { get; set; }

        private FbConnectionStringBuilder fbConnectionStringBuilder;

        public FbFirebird()
        {
            ArquivoDeConfiguracao = Application.StartupPath + "\\ConectionString.ini";
            fbConnectionStringBuilder = new FbConnectionStringBuilder();
        }

        public string StringConexao()
        {
            fbConnectionStringBuilder.Charset = "utf-8";
            fbConnectionStringBuilder.DataSource = "localhost";
            fbConnectionStringBuilder.Database = "Criptor";
            fbConnectionStringBuilder.UserID = "sysdba";
            fbConnectionStringBuilder.Password = "masterkey";
            fbConnectionStringBuilder.ConnectionTimeout = 3600;

            return fbConnectionStringBuilder.ConnectionString;
        }
    }
}
