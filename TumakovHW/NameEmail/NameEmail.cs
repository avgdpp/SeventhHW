using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
namespace TumakovHW.NameEmail
{
    internal class NameEmail
    {
        private static string _path = $"{Directory.GetCurrentDirectory()}\\..\\..\\..\\NameEmail";
        public static string Path { get { return _path; } }
        public static void SearchEmail(ref string str)
        {
            Regex regex = new Regex(@"[a-z0-9]*@[a-z]*\.[a-z]{2,}");
            MatchCollection matches = regex.Matches(str.ToLower());
            if (matches.Count > 0)
            {
                str = matches[0].Value;
            }
            else
            {
                str = string.Empty;
            }
        }
        public static void GetFile()
        {
            string[] splitedString = new string[2];
            string userInf = string.Empty;
            string email = string.Empty;
            if (File.Exists($"{Path}\\output.txt"))
            {
                File.Delete($"{Path}\\output.txt");
            }
            using (StreamWriter stream = new StreamWriter($"{Path}\\output.txt", true))
            {
                foreach (var line in File.ReadLines($"{Path}\\input.txt"))
                {
                    splitedString = line.Split('#');
                    if (splitedString.Length > 1)
                    {
                        userInf = splitedString[0];
                        email = splitedString[1].Trim();
                        SearchEmail(ref email);
                        if (email != string.Empty)
                        {
                            stream.Write(string.Join(" ", userInf.Trim(), email.Trim(), '\n'));
                        }
                    }
                }
            }

        }
    }
}
