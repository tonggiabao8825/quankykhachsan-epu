using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace QuanLyKhachSan_Tung.zhelp
{
    public class Support
    {
        public string EncryptMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // giống "%02x" trong Java
                }
                return sb.ToString();
            }
        }
        public bool IsValidGmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim().ToLower();
            return email.EndsWith("@gmail.com") && email.Length > 10 && email.Count(c => c == '@') == 1;
        }
        public bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return false;

            // Regex: ít nhất 6 ký tự, có chữ hoa, chữ thường, ký tự đặc biệt
            var regex = new System.Text.RegularExpressions.Regex(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*[!@#$%^&*]).{6,}$");
            return regex.IsMatch(password);
        }
    }
}
