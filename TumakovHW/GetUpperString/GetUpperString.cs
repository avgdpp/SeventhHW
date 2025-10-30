namespace TumakovHW.GetUpperString
{
    internal class GetUpperString
    {
        private static string _path = $"{Directory.GetCurrentDirectory()}\\..\\..\\..\\GetUpperString";
        public static string Path {  get { return _path; } }
        public static void WriteToFile(string str) 
        {
            if (File.Exists($"{Path}\\ans.txt"))
            {
                File.Delete($"{Path}\\ans.txt");
            }
            using (StreamWriter stream = new StreamWriter($"{Path}\\ans.txt", true))
            {
                stream.Write(str);
            }
        }
        public static void GetValues()
        {
            Console.WriteLine("введите название файла с расширением файла(.txt)");
            string name = Console.ReadLine();
            if (File.Exists($"{Path}\\{name}"))
            {
                string str = File.ReadAllText($"{Directory.GetCurrentDirectory()}\\..\\..\\..\\GetUpperString\\{name}").ToUpper();
                WriteToFile(str);
            }
            else
            {
                throw new Exception("файл не найден");
            }
        }
    }
}
