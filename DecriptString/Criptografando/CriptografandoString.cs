using System;
using System.Security.Cryptography;
using System.Text;

namespace CriptString
{
    public class CriptografandoString
    {
        public static string Criptografar(string message, string parametro = "padrao")
        {
            try
            {
                UTF8Encoding utF8Encoding = new UTF8Encoding();
                MD5CryptoServiceProvider cryptoServiceProvider1 = new MD5CryptoServiceProvider();
                byte[] hash = cryptoServiceProvider1.ComputeHash(utF8Encoding.GetBytes(parametro));
                TripleDESCryptoServiceProvider cryptoServiceProvider2 = new TripleDESCryptoServiceProvider();
                cryptoServiceProvider2.Key = hash;
                cryptoServiceProvider2.Mode = CipherMode.ECB;
                cryptoServiceProvider2.Padding = PaddingMode.PKCS7;
                byte[] bytes = utF8Encoding.GetBytes(message);
                byte[] inArray;
                try
                {
                    inArray = cryptoServiceProvider2.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
                }
                finally
                {
                    cryptoServiceProvider2.Clear();
                    cryptoServiceProvider1.Clear();
                }
                return Convert.ToBase64String(inArray);
            }
            catch (Exception e)
            {
                return "Não foi possivel processar sua requisição\n" + e.Message;
            }
        }

        public static string Descriptografar(string message, string parametro = "padrao")
        {
            try
            {
                UTF8Encoding utF8Encoding = new UTF8Encoding();
                MD5CryptoServiceProvider cryptoServiceProvider1 = new MD5CryptoServiceProvider();
                byte[] hash = cryptoServiceProvider1.ComputeHash(utF8Encoding.GetBytes(parametro));
                TripleDESCryptoServiceProvider cryptoServiceProvider2 = new TripleDESCryptoServiceProvider();
                cryptoServiceProvider2.Key = hash;
                cryptoServiceProvider2.Mode = CipherMode.ECB;
                cryptoServiceProvider2.Padding = PaddingMode.PKCS7;
                byte[] inputBuffer = Convert.FromBase64String(message);
                byte[] bytes;
                try
                {
                    bytes = cryptoServiceProvider2.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);
                }
                finally
                {
                    cryptoServiceProvider2.Clear();
                    cryptoServiceProvider1.Clear();
                }
                return utF8Encoding.GetString(bytes);
            }
            catch (Exception e)
            {
                return "Não foi possivel processar sua requisição\n" + e.Message;
            }
        }
    }
}

