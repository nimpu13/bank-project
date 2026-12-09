using ClassLibrary.Enums;
using System.Text.Json.Serialization;

namespace ClassLibrary
{
    public class Account
    {
        public int id;
        public string firstName;
        public string lastName;
        public string password;
        public List<Money> allDeposit;
        public List<Transaktion> story;
        public Account(int id, string firstName, string lastName, string password)
        {
            this.id = id;
            this.firstName = firstName;
            this.lastName = lastName;
            this.password = password;
            allDeposit = new List<Money>() { new Money(0, TypeMoney.RUB), new Money(0, TypeMoney.USD), new Money(0, TypeMoney.EUR) };
            story = new List<Transaktion>();
        }
        public Money? SearchDeposit(TypeMoney tm)
        {
            Money? deposit = allDeposit.FirstOrDefault(x => x.TM == tm);
            return deposit;
        }
    }
    public class Money
    {
        public decimal money;
        public TypeMoney TM;
        public Money(decimal money, TypeMoney TM)
        {
            this.money = money;
            this.TM = TM;
        }
    }
    public class Transaktion
    {
        public TypeTransfer typeTrasfer;
        public int firstId; // id отправителя
        public int secondId; // id получателя
        public decimal firstSum;
        public decimal lastSum;
        public TypeMoney typeMoney;
        public DateTime date;
        public decimal newSum;
        public Transaktion(TypeTransfer typeTransfer, int firstId, int secondId, decimal firstSum, decimal lastSum, TypeMoney typeMoney, decimal newSum) // Перевод средств
        {
            this.typeTrasfer = typeTransfer;
            this.firstId = firstId;
            this.secondId = secondId;
            this.firstSum = firstSum;
            this.lastSum = lastSum;
            this.typeMoney = typeMoney;
            date = DateTime.Now;

            // Перенести подсчет новой суммы в конструктор класса (позже)
        }
        public Transaktion(TypeTransfer typeTransfer, int firstId, decimal firstSum, decimal lastSum, TypeMoney typeMoney) // Пополнение или снятие
        {
            this.typeTrasfer = typeTransfer;
            this.firstId = firstId;
            this.lastSum = lastSum;
            this.typeMoney = typeMoney;
            if (typeTransfer == TypeTransfer.plus)
            {
                this.newSum = firstSum + lastSum;
            }
            else if (typeTransfer == TypeTransfer.minus)
            {
                this.newSum = firstSum - lastSum;
            }
            date = DateTime.Now;
        }
    }
    public class Bank
    {
        public int id = -1;
        [JsonInclude]
        public List<Account> allUsers;
        public Bank()
        {
            allUsers = new List<Account>();
            allUsers.Add(new Account(-1, "bank", "bank", "000"));
        }

        /*Написать методы:
         * 2) Конвертация валюты по заданному курсу (курс должен легко меняться)
         * 4) Создание статистики по тратам всех пользователей в суммах и %
         * 3) Просмотр транзакций по конкретному пользователю
         * 
         * 3. Создать внутри класса аккаунт список хранящий в себе все расходы, добавить подписи к каждой траназкции (перевод\пополнение\снятие), при переводах записывать информацию: (Кто перевел и кому, какую сумму, в какой валюте, дату и время операции)
         * информация о переводха должна сохраняться в истории отправителя и в истории получателя.
         * 
         * Сделать сохранение данных не в памяти, а в файле (любой формат)
         * 
         * 1) Перевод средств от одного пользователя к другому +
         * 5) Получение списка зарегестрированных пользователей +
         * 6) Регистрация аккаунта на стороне банка +
         */
        public bool registrationAccount(string firstName, string lastName, string password)
        {
            Random random = new Random();
            bool copyId = true;
            if (allUsers.Count > 0)
            {
                foreach (Account account in allUsers)
                {
                    if (account.firstName == firstName && account.lastName == lastName)
                    {
                        return false;
                    }
                }
            }
            id = random.Next(1, 1001);
            while (copyId)
            {
                copyId = false;
                foreach (Account account in allUsers)
                {
                    if (account.id == id)
                    {
                        copyId = true;
                    }
                }
                if (copyId)
                {
                    id = random.Next(1, 1001);
                }
            }
            allUsers.Add(new Account(id, firstName, lastName, password));
            return true;
        } //Регистрация
        public int convertId(int id)
        {
            for (int i = 0; i < allUsers.Count; i++)
            {
                if (allUsers[i].id == id)
                {
                    return i;
                }
            }
            return -2;
        } //Првоерить где используется (не трогать чтобы ничего не сломать)
        public int getIndex(string firstName, string lastName)
        {
            for (int i = 0; i < allUsers.Count; i++)
            {
                if (allUsers[i].firstName == firstName && allUsers[i].lastName == lastName)
                {
                    return i;
                }
            }
            return -2;
        } //Возвращает индекс пользователя после авторизации
        public void infoUsers()
        {
            Console.WriteLine($"ID | Фамилия | Имя");
            foreach (Account account in allUsers)
            {
                Console.WriteLine($"{account.id} | {account.firstName} | {account.lastName}");
            }
        }
        public void storyUser(int index)//список всех трансакций пользователя
        {
            Console.WriteLine($"{allUsers[index].id} | {allUsers[index].firstName} | {allUsers[index].lastName}");
            Console.WriteLine("--------------------------------------------------");

            foreach (Transaktion transaction in allUsers[index].story)
            {
                if (transaction.typeTrasfer == TypeTransfer.plus || transaction.typeTrasfer == TypeTransfer.minus)
                {
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine($"{transaction.date} | {transaction.typeTrasfer} | {transaction.lastSum} {transaction.typeMoney} | {transaction.newSum}");
                    Console.WriteLine("--------------------------------------------------");
                }
                else if (transaction.typeTrasfer == TypeTransfer.perevod)
                {
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine($"Перевод от {allUsers[transaction.firstId].firstName} {allUsers[transaction.firstId].lastName}");
                    Console.WriteLine($"{transaction.date} | {transaction.typeTrasfer} | {transaction.firstSum} {transaction.typeMoney}| {transaction.lastSum} {transaction.typeMoney} | {transaction.newSum}");
                    Console.WriteLine("--------------------------------------------------");
                }
                else
                {
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine("Неизвестная операция");
                    Console.WriteLine("--------------------------------------------------");
                }
            }
        }
        public bool login(string firstName, string lastName, string password)
        {
            foreach (Account account in allUsers)
            {
                if(account.firstName == firstName && account.lastName == lastName && account.password == password)
                {
                    return true;
                }
            }
            return false;
        }//Авторизация
        public IReadOnlyList<Money> GetDeposits(int index)//Возвращает копию списка для чтения, изменить оригинал через нее нельзя
        {
            return allUsers[index].allDeposit;
        }
        public bool depositMoney(int index, TypeMoney tm, decimal sum)
        {
            if (sum <= 0) { return false; }

            Money? deposit = allUsers[index].SearchDeposit(tm);

            if (deposit == null) { return false; }

            decimal money = deposit.money;

            allUsers[index].story.Add(new Transaktion(TypeTransfer.plus, index, money, sum, tm));

            deposit.money += sum;

            return true;

        }//Пополнение счета
        public bool withdrawMoney(int index, TypeMoney tm, decimal sum)//Снятие денег со счета
        {
            if (sum <= 0) { return false; }
            Money? deposit = allUsers[index].SearchDeposit(tm);

            if (deposit == null) { return false; }

            if (deposit.money - sum >= 0)
            {
                allUsers[index].story.Add(new Transaktion(TypeTransfer.minus, index, deposit.money, sum, tm));
                deposit.money -= sum;
            }
            return true;
        }
        public bool transfer2(int index, string firstName, string lastName, decimal sum, TypeMoney tm)
        {
            int index2 = -3;
            if (sum <= 0) { return false; }
            for (int i = 0; i < allUsers.Count; i++)
            {
                if (allUsers[i].firstName == firstName && allUsers[i].lastName == lastName)
                {
                    index2 = i;
                    break;
                }
            }
            if (index2 == -3) { return false; }
            Money? from = allUsers[index].SearchDeposit(tm);
            Money? to = allUsers[index2].SearchDeposit(tm);

            if (from == null || to == null) { return false; }
            if (from.money < sum) { return false; } // На счету отправителя не хватило денег
            else
            {
                if (!withdrawMoney(index, tm, sum)) { return false; }
                depositMoney(index2, tm, sum);
                return true;
            }
        }//Перевод средства со счета, на счет
    }//Добавить в Транзакции информацию о получателе и отправителе
}
