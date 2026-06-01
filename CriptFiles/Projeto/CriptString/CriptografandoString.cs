// Decompiled with JetBrains decompiler
// Type: CriptString.CriptografandoString
// Assembly: CriptString, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 89D0D4C4-7A90-41FC-A8D5-D0C2B26D0224
// Assembly location: I:\BACKUP-PROJETOS-C#\CriptFiles\CriptString.dll

using System;
using System.Security.Cryptography;
using System.Text;

namespace CriptString
{
  public class CriptografandoString
  {
    private const string Senha = "master@1";

    public static string Criptografar(string message)
    {
      UTF8Encoding utF8Encoding = new UTF8Encoding();
      MD5CryptoServiceProvider cryptoServiceProvider1 = new MD5CryptoServiceProvider();
      byte[] hash = cryptoServiceProvider1.ComputeHash(utF8Encoding.GetBytes("master@1"));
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

    public static string Descriptografar(string message)
    {
      UTF8Encoding utF8Encoding = new UTF8Encoding();
      MD5CryptoServiceProvider cryptoServiceProvider1 = new MD5CryptoServiceProvider();
      byte[] hash = cryptoServiceProvider1.ComputeHash(utF8Encoding.GetBytes("master@1"));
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
  }
}
