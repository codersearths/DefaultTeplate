using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Cryptography;
using System.Text;


namespace WebApplication1.Models
{
    public class UtilityClass
    {
        private static string key = "a@s_w7)9_d745";
        public static string Encryptword(string Encryptval)
        {
            string ret = string.Empty;
            try
            {
                byte[] SrctArray;
                byte[] EnctArray = UTF8Encoding.UTF8.GetBytes(Encryptval);
                SrctArray = UTF8Encoding.UTF8.GetBytes(key);
                TripleDESCryptoServiceProvider objt = new TripleDESCryptoServiceProvider();
                MD5CryptoServiceProvider objcrpt = new MD5CryptoServiceProvider();
                SrctArray = objcrpt.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                objcrpt.Clear();
                objt.Key = SrctArray;
                objt.Mode = CipherMode.ECB;
                objt.Padding = PaddingMode.PKCS7;
                ICryptoTransform crptotrns = objt.CreateEncryptor();
                byte[] resArray = crptotrns.TransformFinalBlock(EnctArray, 0, EnctArray.Length);
                objt.Clear();
                ret = Convert.ToBase64String(resArray, 0, resArray.Length);
                ret = ret.Replace("+", "_plus_");
                ret = ret.Replace(" ", "_space_");
                ret = ret.Replace("/", "_slash_");
                ret = ret.Replace("%", "_modulo_");
                ret = ret.Replace("~", "_tild_");
                ret = ret.Replace(".", "_dot_");
                return ret;
            }
            catch (Exception)
            {
            }
            return ret;
        }

        public static string Decryptword(string DecryptText)
        {
            string ret = string.Empty;
            try
            {
                DecryptText = DecryptText.Replace("_plus_", "+");
                DecryptText = DecryptText.Replace("_space_", " ");
                DecryptText = DecryptText.Replace("_slash_", "/");
                DecryptText = DecryptText.Replace("_modulo_", "%");
                DecryptText = DecryptText.Replace("_tild_", "~");
                DecryptText = DecryptText.Replace("_dot_", ".");

                byte[] SrctArray;
                byte[] DrctArray = Convert.FromBase64String(DecryptText);
                SrctArray = UTF8Encoding.UTF8.GetBytes(key);
                TripleDESCryptoServiceProvider objt = new TripleDESCryptoServiceProvider();
                MD5CryptoServiceProvider objmdcript = new MD5CryptoServiceProvider();
                SrctArray = objmdcript.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                objmdcript.Clear();
                objt.Key = SrctArray;
                objt.Mode = CipherMode.ECB;
                objt.Padding = PaddingMode.PKCS7;
                ICryptoTransform crptotrns = objt.CreateDecryptor();
                byte[] resArray = crptotrns.TransformFinalBlock(DrctArray, 0, DrctArray.Length);
                objt.Clear();
                ret = UTF8Encoding.UTF8.GetString(resArray);
                return ret;
            }
            catch (Exception)
            {
            }
            return ret;
        }

    }
}
