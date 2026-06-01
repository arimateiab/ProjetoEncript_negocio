using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Data;
using System.IO;
using System.Net.Mime;
using BancoDeDados;
using CriptString;
using Decript.Email;

namespace RegraNegocio
{
    public class Crud
    {
        public Crud()
        {
            
        }

        public string Logando(string usuario, string senha)
        {
            AcessoBancoDadosSqlServerCe acessoBancoDadosSqlServerCe = new AcessoBancoDadosSqlServerCe();

            //APENAS EXECUTAR A CRIAÇÃO DO BANCAO CASO ELE NÃO EXISTA
            if (!File.Exists(Application.StartupPath + "\\DBCRIPTOGRAFIA.sdf"))
            {
                var resultadoCriacaoBanco = acessoBancoDadosSqlServerCe.CriarBanco();
                if (resultadoCriacaoBanco == 1)
                {
                    return "N";
                }
                if (resultadoCriacaoBanco == 3)
                {
                    string erro_banco = "erroBanco";
                }
            }
            return acessoBancoDadosSqlServerCe.Logar(usuario, CriptografandoString.Criptografar(senha));
        }

        public string InserirServidor(DadosAcessoServidorEmail dadosAcessoServidorEmail)
        {
            AcessoBancoDadosSqlServerCe acessoBancoDadosSqlServerCe = new AcessoBancoDadosSqlServerCe();

            acessoBancoDadosSqlServerCe.LimparParametros();
            acessoBancoDadosSqlServerCe.AdicionarParametros("@servidor", dadosAcessoServidorEmail.Servidor);
            acessoBancoDadosSqlServerCe.AdicionarParametros("@usuario", dadosAcessoServidorEmail.Usuario);
            acessoBancoDadosSqlServerCe.AdicionarParametros("@senha",
                CriptografandoString.Criptografar(dadosAcessoServidorEmail.Senha, "senha"));
            acessoBancoDadosSqlServerCe.AdicionarParametros("@seguranca", dadosAcessoServidorEmail.Seguranca);
            acessoBancoDadosSqlServerCe.AdicionarParametros("@porta", dadosAcessoServidorEmail.Porta);

            string sservidor =
                "insert into TBLSERVIDOREMAIL (SERVIDOR ,USUARIO ,SENHA	,SEGURANCA	,PORTA)	values	(@servidor, @usuario, @senha, @seguranca, @porta)";
            return acessoBancoDadosSqlServerCe.ExecutaManipulacao(CommandType.Text, sservidor);
        }

        public string InserirMensagem(Mensagem mensagem, string corpo)
        {
            //É PRECISO PASSAR O CAMINHO DO ARQUIVO ONDE ESTÁ A MENSAGEM
            var acessoBancoDadosSqlServerCe = new AcessoBancoDadosSqlServerCe();
            string query = String.Format(
                "INSERT INTO [TBLMENSAGEM] ([REMETENTE],[DESTINATARIO],[ASSUNTO],[CORPOMENSAGEM],[PARAMETRODECRIPTOGRAFIA], [DATA]) VALUES('{0}', '{1}', '{2}', '{3}', '{4}', '{5}')",
                mensagem.Remetente, mensagem.Destinatario, mensagem.Assunto, corpo, mensagem.ParametroDeCriptografia,
                mensagem.DataAcao);

            acessoBancoDadosSqlServerCe.IdInserido = mensagem.ID;
            return acessoBancoDadosSqlServerCe.ExecutaManipulacao(CommandType.Text, query);
        }

        public string InserirTextoPuro(string texto, string parametro)
        {
            //É PRECISO PASSAR O CAMINHO DO ARQUIVO ONDE ESTÁ A MENSAGEM
            var acessoBancoDadosSqlServerCe = new AcessoBancoDadosSqlServerCe();
            string query =
                String.Format("INSERT INTO [TBLTEXTOS] ([TextoCriptografado], [Parametro]) VALUES('{0}', '{1}')", texto,
                    parametro);
            return acessoBancoDadosSqlServerCe.ExecutaManipulacao(CommandType.Text, query);
        }

        public string ExcluirTextoPuro(int id)
        {
            //É PRECISO PASSAR O CAMINHO DO ARQUIVO ONDE ESTÁ A MENSAGEM
            var acessoBancoDadosSqlServerCe = new AcessoBancoDadosSqlServerCe();
            string query = String.Format("DELETE FROM [TBLTEXTOS] WHERE TextoID = {0}", id);
            return acessoBancoDadosSqlServerCe.ExecutaManipulacao(CommandType.Text, query);
        }

        public string AtualizandoServidor(DadosAcessoServidorEmail dadosAcessoServidorEmail)
        {
            var basedeDados = new AcessoBancoDadosSqlServerCe();

            basedeDados.LimparParametros();
            basedeDados.AdicionarParametros("NID", dadosAcessoServidorEmail.ID);
            basedeDados.AdicionarParametros("NSERVIDOR", dadosAcessoServidorEmail.Usuario);
            basedeDados.AdicionarParametros("NUSUARIO", dadosAcessoServidorEmail.Servidor);
            basedeDados.AdicionarParametros("NSENHA",
                CriptografandoString.Criptografar(dadosAcessoServidorEmail.Senha, "senha"));
            basedeDados.AdicionarParametros("NSEGURANCA", dadosAcessoServidorEmail.Seguranca);
            basedeDados.AdicionarParametros("NPORTA", dadosAcessoServidorEmail.Porta);


            basedeDados.IdInserido = dadosAcessoServidorEmail.ID;
            var inserir = basedeDados.ExecutaManipulacao(CommandType.StoredProcedure, "USPATUALIZARSERVIDOR");
            return inserir;
        }

        public List<DadosAcessoServidorEmail> SelecionarServidor()
        {
            DadosAcessoServidorEmail servidorEmail = new DadosAcessoServidorEmail();
            List<DadosAcessoServidorEmail> servidor = new List<DadosAcessoServidorEmail>();

            try
            {
                var dt = new AcessoBancoDadosSqlServerCe().ConsultaRegistro(CommandType.Text,
                    "select * from TBLSERVIDOREMAIL");

                foreach (DataRow dataRow in dt.Rows)
                {
                    servidorEmail.ID = Convert.ToInt32(dataRow["ID"]);
                    servidorEmail.Servidor = dataRow["SERVIDOR"].ToString();
                    servidorEmail.Usuario = dataRow["USUARIO"].ToString();
                    servidorEmail.Senha = CriptografandoString.Descriptografar(dataRow["SENHA"].ToString(), "senha");
                    servidorEmail.Seguranca = Convert.ToInt32(dataRow["SEGURANCA"]);
                    servidorEmail.Porta = Convert.ToInt32(dataRow["PORTA"]);

                    servidor.Add(servidorEmail);
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }

            return servidor;
        }

        public string ResetarConfigServidor()
        {
            try
            {
                new AcessoBancoDadosSqlServerCe().ExecutaManipulacao(CommandType.Text, "delete from TBLSERVIDOREMAIL");
                return
                    "Configuração resetada\n\n\rNão tem nenhuma configuração de servidor no sistema\n\n\rDessa forma não é possível enviar e-mail";
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public DataTable MensagensSalvas()
        {
            try
            {
                var dt = new AcessoBancoDadosSqlServerCe().ConsultaRegistro(CommandType.Text,
                    "select * from TBLMENSAGEM");
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable TextosPuros()
        {
            try
            {
                var dt = new AcessoBancoDadosSqlServerCe().ConsultaRegistro(CommandType.Text,
                    "select * from TBLTEXTOS");
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string CadUsuario(Usuarios usuario)
        {
            try
            {
                AcessoBancoDadosSqlServerCe acessoBancoDadosSqlServerCe = new AcessoBancoDadosSqlServerCe();
                acessoBancoDadosSqlServerCe.LimparParametros();

                acessoBancoDadosSqlServerCe.AdicionarParametros("@Nome", usuario.Nome);
                acessoBancoDadosSqlServerCe.AdicionarParametros("@Usuario", usuario.Login);
                acessoBancoDadosSqlServerCe.AdicionarParametros("@Senha",
                    CriptografandoString.Criptografar(usuario.Senha));
                acessoBancoDadosSqlServerCe.AdicionarParametros("@PrivilegioId", usuario.PrivilegioId);

                string comando =
                    "INSERT INTO [USUARIO] ([Nome], [Login], [Senha], [PrivilegioId]) VALUES (@Nome, @Usuario, @Senha, @PrivilegioId)";
                return acessoBancoDadosSqlServerCe.ExecutaManipulacao(CommandType.Text, comando);

            }
            catch (Exception e)
            {

                throw new Exception(e.Message);
            }
        }

        public List<Usuarios> UsuariosCadastrados()
        {
            List<Usuarios> users = new List<Usuarios>();
            try
            {
                var dt = new AcessoBancoDadosSqlServerCe().ConsultaRegistro(CommandType.Text, "select * from USUARIO");
                foreach (DataRow usuario in dt.Rows)
                {
                    Usuarios usuarios = new Usuarios
                    {
                        UsuarioId = (int) usuario["UsuarioId"],
                        Nome = usuario["Nome"].ToString(),
                        Login = usuario["Login"].ToString(),
                        Senha = usuario["Senha"].ToString(),
                        PrivilegioId = (int) usuario["PrivilegioId"]
                    };
                    users.Add(usuarios);
                }

                return users;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string InserirUsuario(Usuarios user)
        {
            try
            {
                var acessoBancoDadosSqlServerCe = new AcessoBancoDadosSqlServerCe();
                string query = string.Format("INSERT INTO [USUARIO] ([Nome], [Login], [Senha], [PrivilegioId]) VALUES('{0}', '{1}', '{2}', '{3}')", user.Nome, user.Login, user.Senha, user.PrivilegioId);
                return acessoBancoDadosSqlServerCe.ExecutaManipulacao(CommandType.Text, query);
            }
            catch (Exception e)
            {
                throw new  Exception(e.Message);
            }
        }

        public List<Privilegio> PrivilegiosCadastrados()
        {
            List<Privilegio> privilegioss = new List<Privilegio>();
            try
            {
                var dt = new AcessoBancoDadosSqlServerCe().ConsultaRegistro(CommandType.Text, "select * from PRIVILEGIO");
                foreach (DataRow privi in dt.Rows)
                {
                    Privilegio privilegio = new Privilegio
                    {
                        PrivilegioId = (int)privi["PrivilegioId"],
                        Descricao = privi["Descricao"].ToString()
                    };
                    privilegioss.Add(privilegio);
                }

                return privilegioss;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
