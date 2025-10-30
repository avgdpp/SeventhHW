namespace TumakovHW.BankAccount
{
    internal class BankAccount
    {
        private Guid _id;
        private decimal _balance;
        private AccountType _type;
        public static void Write(BankAccount usersAccount)
        {
            Console.WriteLine($"айди: {usersAccount._id}, баланс: {usersAccount._balance}, тип счета: {usersAccount._type}");
        }
        public static void Read(BankAccount usersAccount)
        {
            decimal balance = 0;
            AccountType type;
            usersAccount._id = Guid.NewGuid();
            Console.WriteLine("введите баланс(десятичнию часть введите после запятой 131,123)");
            if (decimal.TryParse(Console.ReadLine(), out balance) && balance > 0)
            {
                usersAccount._balance = balance;
            }
            else
            {
                throw new Exception("введеные данные для баланса некорректны");
            }
            Console.WriteLine("введите тип (возможные типы: investment, savings, current, deposit, credit)");
            if (AccountType.TryParse(Console.ReadLine(), out type))
            {
                usersAccount._type = type;
            }
            else
            {
                throw new Exception("введеного типа счета не существует");
            }
        }
        public static void Deposit(BankAccount userAccount)
        {
            Console.WriteLine("введите сумму пополнения");
            decimal value;
            if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
            {
                userAccount._balance += value;
            }
            else
            {
                throw new Exception("ошибка ввода");
            }
        }
        public static void Withdraw(BankAccount userAccount)
        {
            Console.WriteLine("введите сумму вывода");
            decimal value;
            if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
            {
                if (userAccount._balance > value)
                {
                    userAccount._balance -= value;
                }
                else
                {
                    Console.WriteLine("недостаточно средств");
                }
            }
            else
            {
                throw new Exception("ошибка ввода");
            }
        }

        public void Transfer(BankAccount account, decimal value)
        {
            if (_balance < value)
            {
                Console.WriteLine("операция отклонена, недостаточно средств");
            }
            else
            {
                _balance -= value;
                account._balance = value;
                Console.WriteLine($"операция успешна, ваш балан {_balance}");
            }
        }
    }
}
