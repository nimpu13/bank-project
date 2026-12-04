/* Ввод транзакции: сумма (обязательно положительная), тип (доход/расход), категория (еда, транспорт, жильё и т.п.), дата (по умолчанию — сегодня), комментарий.
*Вывод списка транзакций с фильтрами: по типу, по категории, за период (последние N дней).
*Сводная статистика: общий доход, общий расход, остаток, топ‑3 категории по расходам.
*Лимит на категорию: пользователь задаёт лимит (например, «еда — 10 000 руб.»), программа показывает, сколько осталось.
*Сохранение/загрузка: JSON‑файл (System.Text.Json) или CSV.
*Обработка ошибок: нельзя ввести отрицательную сумму, нельзя пустую категорию, нельзя дату из будущего */

using System.Security.Principal;

Bank bank = new Bank();
bool main = true;
bool start = true;
bool bankAuth = false;
bool userAuth = false;
int currentUser = -2; //пользователь авторизованный в данный момент времени
while (main)
{
    while (start)
    {
        Console.WriteLine("Выберите действие:\n 1)Регистрация\n 2)Войти\n 3)Закрыть приложение");
        switch (Console.ReadKey(true).Key)
        {
            case ConsoleKey.D1:
                Console.Clear();
                bank.registrationAccount();
                break;
            case ConsoleKey.D2:
                Console.Clear();
                currentUser = bank.login();
                if (bank.allUsers[currentUser].id == -2)
                {
                    Console.WriteLine("Error");
                }
                else if (bank.allUsers[currentUser].id == -1) { bankAuth = true; start = false; }
                else if (bank.allUsers[currentUser].id >= 0) { userAuth = true; start = false; }

                break;
            case ConsoleKey.D3:
                main = false;
                start = false;
                break;

        }
        Console.Clear();
    }
    while (userAuth)
    {
        //Интерфейс пользователя после авторизации
        Console.WriteLine("Выберите действие:\n 1)Выйти в главное меню\n 2)Проверить баланс\n 3)Пополнить счет\n Снять наличные\n 5)Перевести деньги");
        switch (Console.ReadKey(true).Key)
        {
            case ConsoleKey.D1:
                start = true;
                userAuth = false;
                break;
            case ConsoleKey.D2:
                bank.checkBalance(currentUser);
                break;
            case ConsoleKey.D3:
                bank.getBalance(currentUser);
                break;
            case ConsoleKey.D4:
                bank.dropBalance(currentUser);
                break;
            case ConsoleKey.D5:
                bank.transfer(currentUser);
                break;
        }
        Console.Clear();
    }
    while (bankAuth)
    {
        //Интерфейс банка после авторизации
        Console.WriteLine("Выберите действие:\n 1)Список пользователей\n 2)История операций пользователя\n 3)Выйти в главное меню");
        switch (Console.ReadKey(true).Key)
        {
            case ConsoleKey.D1:
                Console.Clear();
                bank.infoUsers();
                Console.ReadKey();
                break;
            case ConsoleKey.D2:
                Console.Clear();
                Console.WriteLine("Введите id пользователя, чью историю операций хотите посмотреть");
                int id = Convert.ToInt32(Console.ReadLine());//Добавить обработку ошибки (если пользователь введет не число)
                if (id >= 0)
                {
                    bank.storyUser(bank.convertId(id));
                }
                else
                {
                    Console.WriteLine("Введен не верный id");
                }
                Console.ReadKey();
                break;
            case ConsoleKey.D3:
                bankAuth = false;
                start = true;
                break;
        }
        Console.Clear();
    }
}
enum TypeMoney
{
    RUB,
    USD,
    EUR
}
enum TypeTransfer
{
    plus,
    minus,
    perevod
}

class Money
{
    public decimal money;
    public TypeMoney TM;
    public Money(decimal money, TypeMoney TM)
    {
        this.money = money;
        this.TM = TM;
    }
}

class Account
{
    public int id;
    public string firstName;
    public string name;
    public string password;
    public List<Money> allDeposit;
    public List<Transaktion> story;
    public Account(int id, string firstName, string name, string password)
    {
        this.id = id;
        this.firstName = firstName;
        this.name = name;
        this.password = password;
        allDeposit = new List<Money>() { new Money(0, TypeMoney.RUB), new Money(0, TypeMoney.USD), new Money(0, TypeMoney.EUR) };
        story = new List<Transaktion>();
    }
}
class Transaktion
{
    public TypeTransfer typeTrasfer;
    public int firstId; // id отправителя
    public int secondId; // id получателя
    public decimal sum;
    public TypeMoney typeMoney;
    public DateTime date;
    public decimal newSum;
    public Transaktion(TypeTransfer typeTransfer, int firstId, int secondId, decimal sum, TypeMoney typeMoney, decimal newSum) // Перевод средств
    {
        this.typeTrasfer = typeTransfer;
        this.firstId = firstId;
        this.secondId = secondId;
        this.sum = sum;
        this.typeMoney = typeMoney;
        date = DateTime.Now;
        this.newSum = newSum;
        // Перенести подсчет новой суммы в конструктор класса (позже)
    }
    public Transaktion(TypeTransfer typeTransfer, int firstId, decimal sum, TypeMoney typeMoney) // Пополнение или снятие средств
    {
        this.typeTrasfer = typeTransfer;
        this.firstId = firstId;
        this.sum = sum;
        this.typeMoney = typeMoney;
        date = DateTime.Now;
    }
}
class Bank
{
    string firstName = "bank";
    string name = "bank";
    public int id = -1;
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
    public void registrationAccount()
    {
        Random random = new Random();
        bool reg = false;
        while (reg == false)
        {
            bool copy = false;
            Console.Write("Введите имя: ");
            string name = Console.ReadLine();
            Console.Write("Введите фамилию: ");
            string firstName = Console.ReadLine();
            Console.Write("Придумайте пароль: ");
            string password = Console.ReadLine();

            if (firstName == null || firstName == "" || name == "" || name == null || password == "" || password == null)
            {
                Console.WriteLine("Заполните все поля.");
            }
            else
            {
                if (allUsers.Count > 0)
                {
                    foreach (Account account in allUsers)
                    {
                        if (account.firstName == firstName && account.name == name)
                        {
                            Console.WriteLine("Такой пользователь уже существует");
                            Console.Clear();
                            copy = true;
                            break;
                        }
                    }
                }
                if (copy == false)
                {
                    bool restart = true;
                    int id = -10;//Поправить позже (id генериться сулчайно и может совпадать)+
                    while (restart)
                    {
                        id = random.Next(1, 1001);
                        foreach (Account account in allUsers)
                        {
                            if (account.id == id) { break; }
                        }
                        restart = false;
                    }
                    allUsers.Add(new Account(id, firstName, name, password));
                    reg = true;
                }
            }
        }
        //Проверки на повторение аккаунтов (теоритический здесь проверяются все данные, фактический буду проверять только имя и фамилию)
    }
    public int convertId(int id)
    {
        for(int i = 0; i<allUsers.Count; i++)
        {
            if(allUsers[i].id == id)
            {
                return i;
            }
        }
        return -2;
    }
    public void infoUsers()
    {
        Console.WriteLine($"ID | Фамилия | Имя");
        foreach (Account account in allUsers)
        {
            Console.WriteLine($"{account.id} | {account.firstName} | {account.name}");
        }
    }
    public void storyUser(int index)//список всех трансакций пользователя
    {
        Console.WriteLine($"{allUsers[index].id} | {allUsers[index].firstName} | {allUsers[index].name}");
        Console.WriteLine("--------------------------------------------------");

        foreach (Transaktion transaction in allUsers[index].story)
        {
            if (transaction.typeTrasfer == TypeTransfer.plus || transaction.typeTrasfer == TypeTransfer.minus)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"{transaction.date} | {transaction.typeTrasfer} | {transaction.sum} {transaction.typeMoney} | {transaction.newSum}");
                Console.WriteLine("--------------------------------------------------");
            }
            else if (transaction.typeTrasfer == TypeTransfer.perevod)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"Перевод от {allUsers[transaction.firstId].firstName} {allUsers[transaction.firstId].name}");
                Console.WriteLine($"{transaction.date} | {transaction.typeTrasfer} | {transaction.sum} {transaction.typeMoney} | {transaction.newSum}");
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
    public int login()
    {
        Console.WriteLine("Введите имя: ");
        string name = Console.ReadLine();
        Console.WriteLine("Введите Фамилию: ");
        string firstName = Console.ReadLine();

        if (allUsers.Count < 2 ) { Console.WriteLine("Пользователь не найден."); }
        else
        {
            for(int i = 0; i<allUsers.Count; i++)
            {
                if (allUsers[i].firstName == firstName && allUsers[i].name == name)
                {
                    Console.WriteLine("Введите пароль: ");
                    string password = Console.ReadLine();
                    if (password == allUsers[i].password)
                    {
                        Console.WriteLine("Вход выполнен успешно");
                        return i;
                    }
                    else
                    {
                        Console.WriteLine("Не верный пароль");
                        Console.ReadKey();
                    }
                }
            }
        }
        return -2;
    }
    public void checkBalance(int index)
    {
        Console.WriteLine($"на вашем счету:\n{allUsers[index].allDeposit[0].money} RUB.\n{allUsers[index].allDeposit[1].money} USD.\n{allUsers[index].allDeposit[2].money} EUR.");
        Console.ReadKey();
    }
    public void getBalance(int index)
    {
        //int tm = 0;
        TypeMoney tm = 0;
        Console.WriteLine("выберите валюту:\n1)RUB\n2)USD\n3)EUR");
        switch (Console.ReadKey(true).Key)
        {
            case ConsoleKey.D1:
                tm = TypeMoney.RUB;
                break;
            case ConsoleKey.D2:
                tm = TypeMoney.USD;
                break;
            case ConsoleKey.D3:
                tm = TypeMoney.EUR;
                break;
        }
        Console.WriteLine("введите сумму пополнения");
        decimal i = Convert.ToDecimal(Console.ReadLine());
        if (i > 0)
        {
            allUsers[index].allDeposit[Convert.ToInt32(tm)].money += i;
            allUsers[index].story.Add(new Transaktion(TypeTransfer.plus, index, i, tm));
        }
    }
    public void dropBalance(int index)
    {
        //int tm = 0;
        TypeMoney tm = 0;
        Console.WriteLine("выберите валюту:\n1)RUB\n2)USD\n3)EUR");
        switch (Console.ReadKey(true).Key)
        {
            case ConsoleKey.D1:
                tm = TypeMoney.RUB;
                break;
            case ConsoleKey.D2:
                tm = TypeMoney.USD;
                break;
            case ConsoleKey.D3:
                tm = TypeMoney.EUR;
                break;
        }
        Console.WriteLine("введите сумму которую хотите снять с карты");
        decimal i = Convert.ToDecimal(Console.ReadLine());
        if (i > 0 && allUsers[index].allDeposit[Convert.ToInt32(tm)].money - i > 0)
        {
            allUsers[index].allDeposit[Convert.ToInt32(tm)].money -= i;
            allUsers[index].story.Add(new Transaktion(TypeTransfer.minus, index, i, tm));
        }
    }
    //public Transaktion(int firstId, decimal sum, TypeMoney TypeMoney) // Пополнение или снятие средств
    public void transfer(int index)
    {
        bool restart = true;
        int toIndex = -1; // Индекс счета получателя
        Console.WriteLine($"на вашем счету:\n{allUsers[index].allDeposit[0].money} RUB.\n{allUsers[index].allDeposit[1].money} USD.\n{allUsers[index].allDeposit[2].money} EUR.");
        Console.Write("\nУкажите имя получателя перевода: ");
        string name = Console.ReadLine();
        Console.Write("\nУкажите фамилию получателя перевода: ");
        string firstName = Console.ReadLine();
        for (int i = 0; i < allUsers.Count; i++)
        {
            if (allUsers[i].name == name && allUsers[i].firstName == firstName)
            {
                toIndex = i;
                break;
            }
        }
        Console.WriteLine("Выберите валюту перевода\n1)RUB\n2)USD\n3)EUR");
        TypeMoney tm = TypeMoney.RUB;
        switch (Console.ReadKey(true).Key)
        {
            case ConsoleKey.D1:
                tm = TypeMoney.RUB;
                break;
            case ConsoleKey.D2:
                tm = TypeMoney.USD;
                break;
            case ConsoleKey.D3:
                tm = TypeMoney.EUR;
                break;
        }
        int iTm = Convert.ToInt32(tm);
        int sum = 0;
        while (restart)
        {
            Console.WriteLine("Введите сумму перевода");
            sum = Convert.ToInt32(Console.ReadLine());
            if (sum < 0)
            {
                Console.WriteLine("Сумма не может быть отрицательной");
            }
            else if (sum == null)
            {
                Console.WriteLine("Указанно некоректное значение");
            }
            else if (allUsers[index].allDeposit[iTm].money < sum)
            {
                Console.WriteLine("На счету недостаточно средств");
            }
            else
            {
                restart = false;
            }
        }

        allUsers[index].story.Add(new Transaktion(TypeTransfer.perevod, index, toIndex, sum, tm, allUsers[index].allDeposit[iTm].money + sum)); //Внесение данных о транзакции в историю аккаунта
        allUsers[index].allDeposit[iTm].money -= sum; //Отправитель перевода
        allUsers[toIndex].story.Add(new Transaktion(TypeTransfer.perevod, index, toIndex, sum, tm, allUsers[toIndex].allDeposit[iTm].money + sum)); //Внесение данных о транзакции в историю аккаунта
        allUsers[toIndex].allDeposit[iTm].money += sum; //Получатель перевода
        // обязательо сделать проверку на дошедший процес
    }
}