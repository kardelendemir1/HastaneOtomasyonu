using System;
using System.Security.Cryptography;
using System.Text;

namespace HastaneOtomasyonu.Helpers
{
    public static class SecurityHelper
    {
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return string.Empty;

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public static bool VerifyTcKimlikNo(string tc)
        {
            if (string.IsNullOrWhiteSpace(tc) || tc.Length != 11)
                return false;

            if (tc[0] == '0')
                return false;

            int[] d = new int[11];
            for (int i = 0; i < 11; i++)
            {
                if (!char.IsDigit(tc[i]))
                    return false;
                d[i] = tc[i] - '0';
            }

            int oddSum = d[0] + d[2] + d[4] + d[6] + d[8];
            int evenSum = d[1] + d[3] + d[5] + d[7];

            int tenth = ((oddSum * 7) - evenSum) % 10;
            if (tenth < 0) tenth += 10;
            if (d[9] != tenth)
                return false;

            int totalFirstTen = 0;
            for (int i = 0; i < 10; i++)
                totalFirstTen += d[i];

            return d[10] == (totalFirstTen % 10);
        }
    }
}
