using ClassLibrary.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClassLibrary
{
    public class Account
    {
        [JsonInclude] public int id { get; private set; }
        [JsonInclude]  public string firstName { get; private set; }
        [JsonInclude] public string lastName { get; private set; }
        [JsonInclude] public string password { get; private set; }
        [JsonInclude] public List<Money> allDeposit { get; private set; }
        [JsonInclude] public List<Transaction> story { get; private set; }
        public Account(int id, string firstName, string lastName, string password)
        {
            this.id = id;
            this.firstName = firstName;
            this.lastName = lastName;
            this.password = password;
            allDeposit = new List<Money>() { new Money(0, TypeMoney.RUB), new Money(0, TypeMoney.USD), new Money(0, TypeMoney.EUR) };
            story = new List<Transaction>();
        }
        public Money? SearchDeposit(TypeMoney tm)
        {
            Money? deposit = allDeposit.FirstOrDefault(x => x.TM == tm);
            return deposit;
        }
        public IReadOnlyList<Money> GetDeposit()
        {
            return allDeposit;
        }
        public IReadOnlyList<Transaction> GetStory()
        {
            return story;
        }
    }
    public class Money
    {
        public decimal money { get; internal set; }
        public TypeMoney TM { get; internal set; }
        public Money(decimal money, TypeMoney TM)
        {
            this.money = money;
            this.TM = TM;
        }
    }
    public class Transaction
    {
        [JsonInclude] public TypeTransfer typeTrasfer { get; set; }
        [JsonInclude] public int firstId { get; private set; } // id отправителя
        [JsonInclude] public int secondId { get; private set; } // id получателя
        [JsonInclude] public decimal firstSum { get; private set; }
        [JsonInclude] public decimal lastSum { get; private set; }
        [JsonInclude] public TypeMoney typeMoney { get; private set; }
        [JsonInclude] public DateTime date { get; private set; }
        [JsonInclude] public decimal newSum { get; private set; }
        [JsonInclude] public string text { get; internal set; }
        public Transaction(TypeTransfer typeTransfer, int firstId, int secondId, decimal firstSum, decimal lastSum, TypeMoney typeMoney, decimal newSum, string text) // Перевод средств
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
        public Transaction(TypeTransfer typeTransfer, int firstId, decimal firstSum, decimal lastSum, TypeMoney typeMoney) // Пополнение или снятие
        {
            this.typeTrasfer = typeTransfer;
            this.firstId = firstId;
            this.lastSum = lastSum;
            this.typeMoney = typeMoney;
            if (typeTransfer == TypeTransfer.plus)
            {
                text = "Пополнение счета";
                this.newSum = firstSum + lastSum;
            }
            else if (typeTransfer == TypeTransfer.minus)
            {
                text = "Снятие наличных";
                this.newSum = firstSum - lastSum;
            }
            date = DateTime.Now;
        }
        public Transaction() { }
    }
    public class Bank
    {
        [JsonInclude] public List<Account> allUsers { get; private set; }
        Random random = new Random();
        public Bank()
        {
            allUsers = new List<Account>();
            allUsers.Add(new Account(-1, "bank", "bank", "000"));
        }
        public bool registrationAccount(string firstName, string lastName, string password)
        {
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
            allUsers.Add(new Account(GenerateId(), firstName, lastName, password));
            return true;
        } //Регистрация
        private int GenerateId()
        {
            bool copyId = true;
            int id = random.Next(1, 1000);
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
                    id = random.Next(1, 1000);
                }
            }
            return id;
        } //Генерация id
        public int GetIndexFromId(int id)
        {
            for (int i = 0; i < allUsers.Count; i++)
            {
                if (allUsers[i].id == id)
                {
                    return i;
                }
            }
            return -2;
        } //Возвращает индекс по ID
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
        public IReadOnlyList<Account> GetInfoAllAccounts()
        {
            return allUsers.ToList();
        }
        public Account getAccount(int index)//Получение аккаунта по id
        {
            Account currentAccount = allUsers[index];
            return currentAccount;
        }
        public bool login(string firstName, string lastName, string password)
        {
            foreach (Account account in allUsers)
            {
                if (account.firstName == firstName && account.lastName == lastName && account.password == password)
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

            allUsers[index].story.Add(new Transaction(TypeTransfer.plus, index, money, sum, tm));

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
                allUsers[index].story.Add(new Transaction(TypeTransfer.minus, index, deposit.money, sum, tm));
                deposit.money -= sum;
                return true;
            }
            else
                return false;
        }
        public bool transaction(int index, string firstName, string lastName, decimal sum, TypeMoney tm)
        {
            int index2 = -3;
            if (sum <= 0) { return false; }
            for (int i = 0; i < allUsers.Count; i++)
            {
                if (allUsers[i].firstName == firstName && allUsers[i].lastName == lastName)
                {
                    if (i == index) { return false; }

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
                allUsers[index].story[allUsers[index].story.Count - 1].text = $"Перевод средств на счет {allUsers[index2].firstName} {allUsers[index2].lastName}";
                allUsers[index2].story[allUsers[index2].story.Count - 1].text = $"Перевод от {allUsers[index].firstName} {allUsers[index].lastName}";
                return true;
            }
        }//Перевод средства со счета, на счет
    }
    public interface IFileReader
    {
        Bank Read(string path);
        void Save(string path, Bank bank);
    }
    public class Json : IFileReader
    {
        public Bank Read(string path)
        {
            if (!File.Exists(path))
                return new Bank();

            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                return JsonSerializer.Deserialize<Bank>(fs) ?? new Bank();
            }
        }
        public void Save(string path, Bank bank)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                JsonSerializer.Serialize<Bank>(fs, bank);
            }
        }
    }
}
