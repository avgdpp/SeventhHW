using TumakovHW.BankAccount;
using TumakovHW.GetUpperString;
using TumakovHW.NameEmail;
using TumakovHW.Song;
using TumakovHW.WordSwapper;
namespace HomeWork
{
    class Program
    {
        public static void isIFormatable(object obj)
        {
            Console.WriteLine($"{obj.GetType()} реализует интерфейс тип IFormatable {obj is IFormattable}");
        }
        public static void asIFormatable(object obj)
        {
            IFormattable formattable = obj as IFormattable;
            Console.WriteLine($"{obj.GetType()} не реализует интерфейс тип IFormatable {obj is IFormattable}");
        }
        public static void Main()
        {
            //задание 8.1
            var user1 = new BankAccount();
            var user2 = new BankAccount();
            Console.WriteLine("данные для пользователя 1");
            BankAccount.Read(user1);
            Console.WriteLine("данные для пользователя 2");
            BankAccount.Read(user2);
            Console.WriteLine("введите суммку, которую хотите перевести");
            if (decimal.TryParse(Console.ReadLine(), out var value))
            {
                user1.Transfer(user2, value);
            }
            else
            {
                Console.WriteLine("ошибка ввода");
            }
            //задание 8.2
            Console.WriteLine($"конечная строка {WordSwapper.Swapper()}");
            //задание 8.3
            GetUpperString.GetValues();
            //задание 8.4
            DateTime date = new DateTime();
            Guid guid = Guid.NewGuid();
            string str = string.Empty;
            isIFormatable(date);
            asIFormatable(date);
            isIFormatable(guid);
            asIFormatable(guid);
            isIFormatable(str);
            asIFormatable(str);
            //домешнее задание 8.1
            NameEmail.GetFile();
            //домашнее задание 8.2
            Song[] playList = 
            {
                new Song(),
                new Song(),
                new Song(),
                new Song()
            };

            for (var i = 0; i < playList.Length; i++) 
            {
                if (i == 0)
                {
                    playList[i].SetInfo(null);
                }
                else
                {
                    playList[i].SetInfo(playList[i - 1]);
                }
            }
            for (var i = 0;i < playList.Length; i++)
            {
                Console.WriteLine($"песня {i + 1}: {playList[i].Title()}");
            }
            Console.WriteLine(playList[0].Equals(playList[1]));
        }
    }
}