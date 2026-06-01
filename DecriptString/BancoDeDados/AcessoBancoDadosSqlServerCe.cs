using System;
using System.Data;
using System.Data.SqlServerCe;
using System.IO;
using System.Windows.Forms;
using CriptString;

namespace BancoDeDados
{
    public class AcessoBancoDadosSqlServerCe
    {
        public string Usuario { get; set; }
        public string Senha { get; set; }

        //CONTROLE DE INSERSÃO
        public int IdInserido { get; set; }

        public AcessoBancoDadosSqlServerCe()
        {
            IdInserido = 0;
        }

        public int CriarBanco()
        {
            try
            {
                if (!File.Exists(Application.StartupPath + "\\DBCRIPTOGRAFIA.sdf"))
                {
                    SqlCeEngine sqlCeEngine = new SqlCeEngine("Data Source=" + Application.StartupPath + "\\DBCRIPTOGRAFIA.sdf");
                    sqlCeEngine.CreateDatabase();
                    CriarTabelas();
                    return 1;
                }
                return 0;
            }
            catch (Exception)
            {
                return 3;
            }
        }

        public SqlCeConnection CriarConexao()
        {
            return new SqlCeConnection("Data Source="+Application.StartupPath+ @"\DBCRIPTOGRAFIA.sdf");
        }

        //LOGAR NO SISTEMA
        public string Logar(string usuario, string senha)
        {
            //aqui preciso chamar a string de conexao
            SqlCeConnection sqlCeConnection = CriarConexao();
            try
            {
                string query = string.Format("select count(UsuarioId) from USUARIO where Login = '{0}' and Senha = '{1}'", usuario, senha);
                SqlCeCommand sqlCeCommand = new SqlCeCommand(query, sqlCeConnection);

                sqlCeConnection.Open();
                int qtd = (int)sqlCeCommand.ExecuteScalar();
                if (qtd == 1)
                {
                    return "Ok";
                }
                else
                {
                    return "Usuário ou senha inválidos";
                }
                
            }
            catch (Exception)
            {
                return "houve um erro no processo";
            }
            finally
            {
                Usuario = String.Empty;
                Senha = String.Empty;
                sqlCeConnection.Close();
            }
        }

        private SqlCeParameterCollection ColecaoParametros = new SqlCeCommand().Parameters;

        public void LimparParametros()
        {
            ColecaoParametros.Clear();
        }

        public void AdicionarParametros(string parametro, object parametroValor)
        {
            ColecaoParametros.Add(new  SqlCeParameter(parametro, parametroValor));
        }

        public string ExecutaManipulacao(CommandType commandType, string nomeStoredProcedureOuTextSql)
        {
            //Criar a conexão
            SqlCeConnection sqlCeConnection = CriarConexao();

            try
            {
                //Abrir a conexão
                sqlCeConnection.Open();

                //Criar comando
                SqlCeCommand sqlCeCommand = sqlCeConnection.CreateCommand();

                //Colocar as coisas dentro do comando
                sqlCeCommand.CommandType = commandType;
                sqlCeCommand.CommandText = nomeStoredProcedureOuTextSql;
                
                
                //adicionar parametros no comando
                foreach (SqlCeParameter colecaoParametro in ColecaoParametros)
                {
                    sqlCeCommand.Parameters.Add(new SqlCeParameter(colecaoParametro.ParameterName, colecaoParametro.Value));
                }

                sqlCeCommand.ExecuteScalar();
                return "Operação realizada com sucesso";

            }
            catch (Exception e)
            {
                return e.Message;
            }
            finally
            {
                sqlCeConnection.Close();
            }

        }
        public DataTable ConsultaRegistro(CommandType commandType, string nomeStoredProcedureOuTextSql)
        {
            //Criar a conexão
            SqlCeConnection sqlCeConnection = CriarConexao();

            try
            {
                //Abrir a conexão
                sqlCeConnection.Open();

                //Criar comando
                SqlCeCommand sqlCeCommand = sqlCeConnection.CreateCommand();

                //Colocar as coisas dentro do comando
                sqlCeCommand.CommandType = commandType;
                sqlCeCommand.CommandText = nomeStoredProcedureOuTextSql;

                SqlCeDataAdapter sqlDataAdapter = new SqlCeDataAdapter(sqlCeCommand);
                DataTable dataTable = new DataTable();
                sqlDataAdapter.Fill(dataTable);

                return dataTable;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            finally
            {
                sqlCeConnection.Close();
            }
        }

        //CRIANDO TABELAS
        private void CriarTabelas()
        {
            string bancoDeDadosTemp = Application.StartupPath + "\\DBCRIPTOGRAFIA.sdf";

            try
            {

                //privilegio
                string privilegio = "CREATE TABLE [PRIVILEGIO] ([PrivilegioId] int NOT NULL IDENTITY(1,1),[Descricao] nvarchar(254) NOT NULL)";
                //mensagem
                string mensagem = "CREATE TABLE [TBLMENSAGEM] ([ID] int NOT NULL IDENTITY(1,1) PRIMARY KEY,[REMETENTE] nvarchar(80) NOT NULL,[DESTINATARIO] nvarchar(80) NOT NULL,[ASSUNTO] nvarchar(80) NOT NULL,[CORPOMENSAGEM] nvarchar(254) NOT NULL,[PARAMETRODECRIPTOGRAFIA] nvarchar(100) NOT NULL,[DATA] datetime)";
                //servidor email
                string servidor = "CREATE TABLE [TBLSERVIDOREMAIL] ([ID] int NOT NULL IDENTITY(1,1) PRIMARY KEY,[SERVIDOR] nvarchar(40) NOT NULL,[USUARIO] nvarchar(80) NOT NULL,[SENHA] nvarchar(50) NOT NULL,[SEGURANCA] int NOT NULL, [PORTA] int NOT NULL)";
                //textos
                string textos = "CREATE TABLE [TBLTEXTOS] ([TextoID] int NOT NULL IDENTITY(1,1), [TextoCriptografado] nvarchar(254) NOT NULL,[Parametro] nvarchar(50))";
                //usuarios
                string usuario = "CREATE TABLE [USUARIO] ([UsuarioId] int NOT NULL IDENTITY(3,1) PRIMARY KEY,[Nome] nvarchar(100) NOT NULL,[Login] nvarchar(100) NOT NULL,[Senha] nvarchar(40) NOT NULL,[PrivilegioId] int NOT NULL DEFAULT 2)";

                ExecutaManipulacao(CommandType.Text, privilegio);
                ExecutaManipulacao(CommandType.Text, mensagem);
                ExecutaManipulacao(CommandType.Text, servidor);
                ExecutaManipulacao(CommandType.Text, textos);
                ExecutaManipulacao(CommandType.Text, usuario);

                //inserindo privilegio
                string adminInserir = "INSERT INTO [PRIVILEGIO] ([Descricao]) VALUES ('Admin')";
                ExecutaManipulacao(CommandType.Text, adminInserir);
                string userInserir = "INSERT INTO [PRIVILEGIO] ([Descricao]) VALUES ('Usuario')";
                ExecutaManipulacao(CommandType.Text, userInserir);

                //inserindo usuario
                string usuarioInserir = "INSERT INTO [USUARIO] ([Nome],[Login],[Senha],[PrivilegioId])VALUES('Administrador','admin','" + CriptografandoString.Criptografar("admin") + "',1)";
                ExecutaManipulacao(CommandType.Text, usuarioInserir);
            }
            catch (Exception e)
            {
                File.Delete(bancoDeDadosTemp);
                throw new Exception(e.Message);
            }
        }
    }
}
