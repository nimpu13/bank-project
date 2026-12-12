/* Ввод транзакции: сумма (обязательно положительная), тип (доход/расход), категория (еда, транспорт, жильё и т.п.), дата (по умолчанию — сегодня), комментарий.
*Вывод списка транзакций с фильтрами: по типу, по категории, за период (последние N дней).
*Сводная статистика: общий доход, общий расход, остаток, топ‑3 категории по расходам.
*Лимит на категорию: пользователь задаёт лимит (например, «еда — 10 000 руб.»), программа показывает, сколько осталось.
*Сохранение/загрузка: JSON‑файл (System.Text.Json) или CSV.
*Обработка ошибок: нельзя ввести отрицательную сумму, нельзя пустую категорию, нельзя дату из будущего */

using ClassLibrary;
using ClassLibrary.Enums;
using System.Text.Json;
string path = "Users.json"; //файл содержащий всех пользователей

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
        Console.WriteLine("Выберите действие:\n 1)Регистрация\n 2)Войти\n 3)Закрыть приложение\n 4) Test записи в файл\n 5) Test чтение из файла");
        switch (Console.ReadKey(true).Key)
        {
            case ConsoleKey.D1:
                bool reg = true;
                while (reg)
                {
                    Console.Clear();
                    Console.Write("Введите имя: ");
                    string firstName = Console.ReadLine();
                    Console.Write("Введите фамилию: ");
                    string lastName = Console.ReadLine();
                    Console.Write("Придумайте пароль: ");
                    string password = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(firstName))
                    {
                        Console.WriteLine("Поле имя не может быть пустым");
                        Console.ReadKey(true);
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(lastName))
                    {
                        Console.WriteLine("Поле фамилия не может быть пустым");
                        Console.ReadKey(true);
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("Поле пароль не может быть пустым");
                        Console.ReadKey(true);
                        continue;
                    }
                    if (!bank.registrationAccount(firstName, lastName, password))
                    {
                        Console.WriteLine("Такой пользователь уже существует");
                        Console.ReadKey(true);
                    }
                    else
                    {
                        Console.WriteLine("Регистрация успешна");
                        Console.ReadKey(true);
                        reg = false;
                    }
                }
                break;
            case ConsoleKey.D2:
                bool tryLogin = true;
                while (tryLogin)
                {
                    Console.Clear();
                    tryLogin = false;
                    Console.Write("Введите имя: ");
                    string firstName = Console.ReadLine();
                    Console.Write("Введите Фамилию: ");
                    string lastName = Console.ReadLine();
                    Console.Write("Введите пароль: ");
                    string password = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(firstName))
                    {
                        Console.WriteLine("Заполните поле: имя");
                        Console.ReadKey();
                        tryLogin = true;
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(lastName))
                    {
                        Console.WriteLine("Заполните поле: фамилия");
                        tryLogin = true;
                        Console.ReadKey();
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("Заполните поле: пароль");
                        tryLogin = true;
                        Console.ReadKey();
                        continue;
                    }

                    if (!bank.login(firstName, lastName, password))
                    {
                        Console.WriteLine("Неудалось войти, пользователь не существует или не верный пароль");
                        tryLogin = true;
                        Console.ReadKey();
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Авторизация успешна");
                        currentUser = bank.getIndex(firstName, lastName);
                        userAuth = true;
                        start = false;
                        Console.ReadKey();
                    }
                }
                break;
            case ConsoleKey.D3:
                main = false;
                start = false;
                break;
            case ConsoleKey.D4:
                using (FileStream file = new FileStream(path, FileMode.OpenOrCreate))
                {
                    JsonSerializer.Serialize(file, bank);
                }
                break;
            case ConsoleKey.D5:
                using (FileStream file = new FileStream(path, FileMode.Open))
                {
                    Bank testBank = JsonSerializer.Deserialize<Bank>(file);
                    foreach (Account b in testBank.allUsers)
                    {
                        Console.WriteLine($"ID: {b.id}\nФамилия: {b.firstName}\nИмя: {b.lastName}\nОстаток на счету RUB: {b.allDeposit[0].money}\nОстаток на счету USD: {b.allDeposit[1].money}\nОстаток на счету EUR: {b.allDeposit[2].money}");
                        Console.WriteLine("-------------------------");
                    }
                    Console.ReadLine();
                }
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
                Console.WriteLine($"На вашем счету:");

                foreach (Money m in bank.GetDeposits(currentUser))
                {
                    Console.WriteLine($"{m.money} {m.TM}");
                }
                Console.ReadKey(true);
                break;
            case ConsoleKey.D3:
                bool inputTypeMoney = true;
                bool inputSum = true;
                TypeMoney tm = TypeMoney.RUB;
                while (inputTypeMoney)
                {
                    Console.WriteLine("Выберите валюту:\n1)RUB\n2)USD\n3)EUR");
                    switch (Console.ReadKey(true).KeyChar)
                    {
                        case '1':
                            tm = TypeMoney.RUB;
                            inputTypeMoney = false;
                            break;
                        case '2':
                            tm = TypeMoney.USD;
                            inputTypeMoney = false;
                            break;
                        case '3':
                            tm = TypeMoney.EUR;
                            inputTypeMoney = false;
                            break;
                        default:
                            Console.WriteLine("Ошибка, выбора валюты");
                            break;
                    }
                }
                while (inputSum)
                {

                    Console.WriteLine("Введите сумму пополнения");
                    if (!decimal.TryParse(Console.ReadLine(), out decimal sum))
                    {
                        Console.WriteLine("Сумма указана неверно");
                        continue;
                    }
                    else
                    {

                        if (sum <= 0)
                        {
                            Console.WriteLine("Сумма пополнения должна быть больше 0");
                        }
                        else if (bank.depositMoney(currentUser, tm, sum))
                        {
                            Console.WriteLine("Пополнение успешно");
                            inputSum = false;
                        }
                        else
                        {
                            Console.WriteLine("Операция не удалась попробуйте снова");
                        }
                    }
                }
                Console.ReadKey(true);
                break;
            case ConsoleKey.D4:
                bool go2 = true;
                while (go2)
                {
                    Console.WriteLine("выберите валюту:\n1)RUB\n2)USD\n3)EUR");
                    TypeMoney tm2 = TypeMoney.RUB;
                    switch (Console.ReadKey(true).KeyChar)
                    {
                        case '1':
                            tm2 = TypeMoney.RUB;
                            break;
                        case '2':
                            tm2 = TypeMoney.USD;
                            break;
                        case '3':
                            tm2 = TypeMoney.EUR;
                            break;
                        default:
                            continue;
                    }
                    Console.WriteLine("введите сумму которую хотите снять с карты");
                    if (!Decimal.TryParse(Console.ReadLine(), out decimal sum))
                    {
                        Console.WriteLine("Сумма указана некоректно");
                        Console.ReadKey();
                        continue;
                    }
                    else if (sum <= 0)
                    {
                        Console.WriteLine("Сумма не может быть равна или меньше 0");
                        Console.ReadKey();
                        continue;
                    }
                    else if (bank.withdrawMoney(currentUser, tm2, sum))
                    {
                        go2 = false;
                        Console.WriteLine($"Операция выполнена, снятие наличных: {sum} {tm2}");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("Операция не выполнена");
                        Console.ReadKey();
                    }
                }
                break;
            case ConsoleKey.D5:
                bool go3 = true;
                TypeMoney tm3 = TypeMoney.RUB;
                while (go3)
                {
                    Console.Write("Введите имя получателя: ");
                    string? firstName = Console.ReadLine();
                    Console.Write("Введите Фамилию получателя: ");
                    string? lastName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                    {
                        Console.WriteLine("Имя и фамилия получателя не могут быть пустыми");
                        continue;
                    }
                    int targetIndex = bank.getIndex(firstName, lastName);
                    if (targetIndex == -3)
                    {
                        Console.WriteLine("Пользователь не найден");
                        continue;
                    }
                    if (currentUser == targetIndex)
                    {
                        Console.WriteLine("Переводить средства самому себе нельзя");
                        continue;
                    }
                    Console.WriteLine($"На вашем счету:");

                    foreach (Money m in bank.GetDeposits(currentUser))
                    {
                        Console.WriteLine($"{m.money} {m.TM}");
                    }
                    Console.Write("Введите сумму перевода: ");
                    if (!Decimal.TryParse(Console.ReadLine(), out decimal sum))
                    {
                        Console.WriteLine("Сумма указана не корректно");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Выберите валюту");
                        switch (Console.ReadKey(true).KeyChar)
                        {
                            case '1':
                                tm = TypeMoney.RUB;
                                break;
                            case '2':
                                tm = TypeMoney.USD;
                                break;
                            case '3':
                                tm = TypeMoney.EUR;
                                break;
                            default:
                                continue;
                        }
                    }
                    if (bank.transaction(currentUser, firstName, lastName, sum, tm))
                    {
                        Console.WriteLine("Перевод выполнен успешно");
                        go3 = false;
                    }
                    else
                    {
                        Console.WriteLine("Операция не выполнена");
                    }
                }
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
                int index;
                if (id >= 0)
                {
                    Account account = bank.getAccount(bank.convertId(id));

                    Console.WriteLine($"{account.id} | {account.firstName} | {account.lastName}");
                    Console.WriteLine("--------------------------------------------------");

                    foreach (Transaktion transaction in account.story)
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
/*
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
*/