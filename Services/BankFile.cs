using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace GranitePayroll.Services
{
    public static class PayslipWriter
    {
        public static string ToJson(Payslip p)
        {
            return JsonConvert.SerializeObject(p, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All });
        }

        // The payslip header image is drawn with GDI+.
        public static void DrawHeader(string path, string employeeName)
        {
            using (var bmp = new Bitmap(600, 80))
            using (var g = Graphics.FromImage(bmp))
            {
                g.DrawString(employeeName, new Font("Arial", 16), Brushes.Black, 10, 20);
                bmp.Save(path);
            }
        }
    }

    public static class BankFile
    {
        private static readonly byte[] Key = Encoding.ASCII.GetBytes("gw-pay16");
        private static readonly byte[] Iv = Encoding.ASCII.GetBytes("00000000");

        public static string Build(List<Payslip> payslips)
        {
            var sb = new StringBuilder("iban,amount,reference\n");
            foreach (var p in payslips)
            {
                sb.Append(p.Iban).Append(',').Append(p.Salary).Append(',').Append(Checksum(p.Iban + p.Salary)).Append('\n');
            }
            return Convert.ToBase64String(Encrypt(sb.ToString()));
        }

        public static string Checksum(string text)
        {
            using (var md5 = MD5.Create())
            {
                return BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "");
            }
        }

        public static byte[] Encrypt(string text)
        {
            using (var des = new DESCryptoServiceProvider { Key = Key, IV = Iv, Mode = CipherMode.ECB })
            using (var ms = new MemoryStream())
            using (var cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write))
            {
                var data = Encoding.UTF8.GetBytes(text);
                cs.Write(data, 0, data.Length);
                cs.FlushFinalBlock();
                return ms.ToArray();
            }
        }

        public static byte[] Sign(byte[] data)
        {
            using (var rsa = new RSACryptoServiceProvider(1024))
            {
                return rsa.SignData(data, new SHA1CryptoServiceProvider());
            }
        }
    }
}
