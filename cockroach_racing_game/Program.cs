public class Tarakans
{
    public string Name { get; set; }
    public string Color { get; set; }
    public double MaxSpeed { get; set; }
    public double Endurance { get; set; }
    public bool IsAlive { get; private set; }
    public int TrainingCount { get; private set; }



    public Tarakans(string name, string color, double maxspeed, double endurance)
    {
        Name = name;
        Color = color;
        MaxSpeed = maxspeed;
        Endurance = endurance;
        IsAlive = true;
        TrainingCount = 0;

    }

    public double Speed()
    {
        if (!IsAlive)
        {
            Console.WriteLine($"{Name} не может бежать, он умер((");
            return 0;
        }
        Random random = new Random();
        return random.NextDouble() * MaxSpeed;

    }
    public bool Training()
    {
        if (!IsAlive)
        {
            Console.WriteLine("Нельзя тренировать мертвого таракана!!");
            return false;
        }
        if (TrainingCount >= 3)
        {
            Console.WriteLine($"{Name} уже достиг максимального количества тренировок!");
            return false;
        }
        Random random = new Random();
        if (random.Next(100) < 25)
        {
            Console.WriteLine($"{Name} погиб во время тренировки");
            IsAlive = false;
            return false;
        }
        int choice = random.Next(1, 101);
        if (choice <= 50)
        {
            MaxSpeed *= 1.2;
            Console.WriteLine($"Максимальная скорость: {MaxSpeed}");
            TrainingCount++;
        }
        if (choice > 50)
        {
            Endurance *= 1.2;
            Console.WriteLine($"Максимальная выносливость: {Endurance}");
            TrainingCount++;
        }
        Console.WriteLine($"{Name} успешно потренировался!");
        Console.WriteLine($"Осталось тренировок: {3 - TrainingCount}");
        return true;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"{Name} {(IsAlive ? "Жив" : "Мертв")} | Максимальная скорость: {MaxSpeed} | Выносливость: {Endurance} | Тренировок: {TrainingCount}/3 ");
    }
}

public class Totalizator
{
    public double Balance { get; private set; }
    public double CurrentBet { get; private set; }

    public Totalizator()
    {
        Balance = 1000;
        CurrentBet = 0;
    }

    public void StartRace(List<Tarakans> tarakans)
    {
        List<Tarakans> AliveTarakans = new List<Tarakans>();
        foreach (Tarakans tarakan in tarakans)
        {
            if (tarakan.IsAlive == true)
            {
                AliveTarakans.Add(tarakan);
            }
        }


        if (AliveTarakans.Count < 2)
        {
            Console.WriteLine($"Для гонки нужно как минимум 2 живых таракана!\nСейчас живых тараканов: {AliveTarakans.Count}");
            return;
        }

        Console.WriteLine("Введите размер ставки");
        string input = Console.ReadLine();

        bool IsNumber = double.TryParse(input, out double bet); // проверка является ли число , если да то создаем bet = input
        if (IsNumber == false || bet <= 0 || bet > Balance)// если ставка меньше 0, ставка это не число, ставка юольше баланса то ошибка
        {
            Console.WriteLine("Некорректная ставка!");
            return;
        }
        CurrentBet = bet;

        // Показать только живых тараканов для выбора
        Console.WriteLine("\nСписок живых тараканов:");
        for (int i = 0; i < AliveTarakans.Count; i++)
        {
            Console.WriteLine($"{i + 1}");
            AliveTarakans[i].DisplayInfo();
        }

        // Выбор таракана для ставки
        Console.WriteLine("Выберите таракана для ставки!");
        if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > AliveTarakans.Count)
        {
            Console.WriteLine("Некорректный выбор таракана!");
            return;
        }

        Tarakans selectedTarakan = AliveTarakans[choice - 1];
        Console.WriteLine($"\nВы поставили на таракана: {selectedTarakan.Name}");

        // Запуск гонки
        Console.WriteLine("\nГОНКА НАЧИНАЕТСЯ!");
        Console.WriteLine("Тараканы бегут...\n");

        Dictionary<Tarakans, double> results = new Dictionary<Tarakans, double>();

        foreach (var tarakan in AliveTarakans)
        {
            double speed = tarakan.Speed();
            results[tarakan] = speed;
            Console.WriteLine($"{tarakan.Name} развил скорость: {speed}");
        }

        var winner = results.Where(x => x.Value > 0)
                           .OrderByDescending(x => x.Value)
                           .FirstOrDefault();

        if (winner.Key == null)
        {
            Console.WriteLine("\n Никто не смог финишировать! Ставка возвращается.");
            return;
        }

        Console.WriteLine($"\n ПОБЕДИТЕЛЬ: {winner.Key.Name} со скоростью {winner.Value}!");

        // 3. И расчет выигрыша тоже один раз!
        if (winner.Key == selectedTarakan)
        {
            double winAmount = CurrentBet * AliveTarakans.Count;
            Balance += winAmount;
            Console.WriteLine($" ВЫ ВЫИГРАЛИ! +{winAmount} руб.");
            Console.WriteLine($" Ваш счет: {Balance} руб.");
        }
        else
        {
            Balance -= CurrentBet;
            Console.WriteLine($" ВЫ ПРОИГРАЛИ! -{CurrentBet} руб.");
            Console.WriteLine($" Ваш счет: {Balance} руб.");
        }

        CurrentBet = 0;
    }

    public void DisplayBalance()
    {
        Console.WriteLine($" Состояние счета: {Balance} руб.");
    }
}

class Program
{
    static List<Tarakans> tarakans = new List<Tarakans>();
    static Totalizator totalizator = new Totalizator();
    static void Main(string[] args)
    {
        // Добавляем несколько тараканов по умолчанию для тестирования
        tarakans.Add(new Tarakans("Спринтер", "Коричневый", 10, 8));
        tarakans.Add(new Tarakans("Усач", "Черный", 8, 12));
        tarakans.Add(new Tarakans("Молния", "Рыжий", 12, 6));

        bool exit = false;
        while (!exit)
        {
            DisplayMenu();
            DisplayStatistics();
            Console.Write("Выберите пункт меню: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        AddTarakan();
                        break;
                    case 2:
                        RemoveTarakan();
                        break;
                    case 3:
                        ShowAllTarakans();
                        break;
                    case 4:
                        TrainTarakan();
                        break;
                    case 5:
                        totalizator.StartRace(tarakans);
                        break;
                    case 6:
                        totalizator.DisplayBalance();
                        break;
                    case 7:
                        exit = true;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Неверный ввод!");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
            Console.Clear();
        }

        static void DisplayMenu()
        {
            Console.WriteLine("🐜 ИМИТАТОР ТАРАКАНЬИХ БЕГОВ 🏁");
            Console.WriteLine("================================");
            Console.WriteLine("Меню:");
            Console.WriteLine("1. Добавить таракана");
            Console.WriteLine("2. Удалить таракана");
            Console.WriteLine("3. Показать всех тараканов");
            Console.WriteLine("4. Потренировать таракана");
            Console.WriteLine("5. Сделать ставку и запустить гонку");
            Console.WriteLine("6. Посмотреть состояние счёта");
            Console.WriteLine("7. Выход");
            Console.WriteLine("================================");
        }

        static void DisplayStatistics()
        {
            int aliveCount = tarakans.Count(c => c.IsAlive);
            int deadCount = tarakans.Count - aliveCount;
            Console.WriteLine($" Статистика: Живых: {aliveCount} | Мертвых: {deadCount} | Всего: {tarakans.Count}");
            Console.WriteLine("================================");
        }

        static void AddTarakan()
        {
            Console.WriteLine("\n ДОБАВЛЕНИЕ НОВОГО ТАРАКАНА");
            Console.Write("Введите имя таракана: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым!");
                return;
            }

            Console.Write("Введите цвет таракана: ");
            string color = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(color))
            {
                Console.WriteLine("Цвет не может быть пустым!");
                return;
            }

            Console.Write("Введите максимальную скорость: ");
            if (!double.TryParse(Console.ReadLine(), out double maxSpeed) || maxSpeed <= 0)
            {
                Console.WriteLine("Некорректная скорость!");
                return;
            }

            Console.Write("Введите выносливость: ");
            if (!double.TryParse(Console.ReadLine(), out double endurance) || endurance <= 0)
            {
                Console.WriteLine("Некорректная выносливость!");
                return;
            }

            Tarakans newTarakan = new Tarakans(name, color, maxSpeed, endurance);
            tarakans.Add(newTarakan);

            Console.WriteLine($" Таракан {name} успешно добавлен!");
        }


        static void RemoveTarakan()
        {
            if (tarakans.Count == 0)
            {
                Console.WriteLine("Список тараканов пуст!");
                return;
            }

            ShowAllTarakans();
            Console.Write("Введите номер таракана для удаления: ");

            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= tarakans.Count)
            {
                string name = tarakans[index - 1].Name;
                tarakans.RemoveAt(index - 1);
                Console.WriteLine($" Таракан {name} удален!");
            }
            else
            {
                Console.WriteLine("Некорректный номер!");
            }
        }
        static void ShowAllTarakans()
        {
            if (tarakans.Count == 0)
            {
                Console.WriteLine("Список тараканов пуст!");
                return;
            }

            Console.WriteLine("\n СПИСОК ВСЕХ ТАРАКАНОВ:");
            for (int i = 0; i < tarakans.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                tarakans[i].DisplayInfo();
            }
        }
        static void TrainTarakan()
        {
            // Показываем только живых тараканов для тренировки
            var aliveTarakans = tarakans.Where(c => c.IsAlive).ToList();

            if (aliveTarakans.Count == 0)
            {
                Console.WriteLine("Нет живых тараканов для тренировки!");
                return;
            }

            Console.WriteLine("\n СПИСОК ЖИВЫХ ТАРАКАНОВ ДЛЯ ТРЕНИРОВКИ:");
            for (int i = 0; i < aliveTarakans.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                aliveTarakans[i].DisplayInfo();
            }

            Console.Write("Выберите номер таракана для тренировки: ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= aliveTarakans.Count)
            {
                Tarakans selectedCockroach = aliveTarakans[choice - 1];
                bool success = selectedCockroach.Training();

                // Если таракан погиб во время тренировки, он остается в списке но с IsAlive = false
                // Это позволяет видеть статистику погибших тараканов
            }
            else
            {
                Console.WriteLine("Некорректный номер!");
            }
        }
    }
}