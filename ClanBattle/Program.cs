using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Commands;
using ClanBattle.Models.Interfaces;
using ClanBattle.Models.Mementos;
using ClanBattle.Models.Services;
using ClanBattle.Models.Visualizers;
using System.Text;

namespace ClanBattle;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var generator = new ClanGenerator();
        var caretaker = new CheckpointCaretaker();
        Clan clan = StartNewGame(generator, caretaker);

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Гра «Бій кланів» — Клан «{clan.Name}»");
            Console.WriteLine($"Збережено контрольних точок: {caretaker.GetCheckpoints().Count}\n");
            Console.WriteLine("1. Переглянути склад клану (Bridge + Decorator)");
            Console.WriteLine("2. Віддати команду від Глави клану (Mediator + Chain of Responsibility + State)");
            Console.WriteLine("3. Створити контрольну точку (Memento)");
            Console.WriteLine("4. Відновити контрольну точку (Memento)");
            Console.WriteLine("0. Вихід");
            Console.Write("\nВаш вибір: ");

            string? mainChoice = Console.ReadLine();

            if (mainChoice == "0")
                break;

            switch (mainChoice)
            {
                case "1":
                    ShowClanMenu(clan);
                    break;
                case "2":
                    bool needRestart = IssueCommandMenu(clan);
                    if (needRestart)
                    {
                        clan = StartNewGame(generator, caretaker);
                    }
                    break;
                case "3":
                    CreateCheckpointMenu(clan, caretaker);
                    break;
                case "4":
                    RestoreCheckpointMenu(clan, caretaker);
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Натисніть будь-яку клавішу...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static Clan StartNewGame(ClanGenerator generator, CheckpointCaretaker caretaker)
    {
        ClanLeader.Reset();
        caretaker.Clear();
        return generator.GenerateClan("Сталевий Щит");
    }

    private static void CreateCheckpointMenu(Clan clan, CheckpointCaretaker caretaker)
    {
        Console.Clear();
        Console.WriteLine("Створення контрольної точки (Memento)\n");
        Console.Write("Введіть назву контрольної точки (або натисніть Enter для автоназви): ");
        string? name = Console.ReadLine();

        IMemento saved = caretaker.Save(clan, name);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nКонтрольну точку збережено: {saved.GetInfo()}");
        Console.ResetColor();
        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
        Console.ReadKey();
    }

    private static void RestoreCheckpointMenu(Clan clan, CheckpointCaretaker caretaker)
    {
        Console.Clear();
        Console.WriteLine("Відновлення контрольної точки (Memento)\n");

        if (!caretaker.HasCheckpoints)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Ще немає жодної збереженої контрольної точки.");
            Console.ResetColor();
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey();
            return;
        }

        var checkpoints = caretaker.GetCheckpoints();
        for (int i = 0; i < checkpoints.Count; i++)
        {
            Console.WriteLine($"  {i + 1} — {checkpoints[i].GetInfo()}");
        }
        Console.WriteLine("  0 — Скасувати");
        Console.Write("\nОберіть номер контрольної точки: ");

        if (!int.TryParse(Console.ReadLine(), out int choice) || choice == 0)
            return;

        if (caretaker.Restore(clan, choice - 1))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nСтан гри відновлено до: {checkpoints[choice - 1].GetInfo()}");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nНевірний номер контрольної точки.");
            Console.ResetColor();
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
        Console.ReadKey();
    }

    private static void ShowClanMenu(Clan clan)
    {
        Console.Clear();
        Console.WriteLine("1. Оберіть СПОСІБ виводу (Реалізація Bridge):");
        Console.WriteLine("  1 — Текстовий вивід із координатами");
        Console.WriteLine("  2 — Псевдографічний вивід фронту");
        Console.Write("\nВаш вибір: ");

        string? rendererChoice = Console.ReadLine();
        IClanRenderer? renderer = rendererChoice switch
        {
            "1" => new TextClanRenderer(),
            "2" => new PseudoGraphicClanRenderer(),
            _ => null
        };

        if (renderer == null)
        {
            Console.WriteLine("Невірний вибір. Натисніть будь-яку клавішу...");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("\n2. Оберіть ОБСЯГ виводу (Абстракція Bridge):");
        Console.WriteLine("  1 — Весь клан (усі загони + глава)");
        Console.WriteLine("  2 — Лише загін воїнів");
        Console.WriteLine("  3 — Лише загін ельфів");
        Console.WriteLine("  4 — Лише загін гномів");
        Console.Write("\nВаш вибір: ");

        string? viewChoice = Console.ReadLine();

        ClanVisualizer? visualizer = viewChoice switch
        {
            "1" => new FullClanVisualizer(clan, renderer),
            "2" => new SquadVisualizer(clan, "Загін воїнів", renderer),
            "3" => new SquadVisualizer(clan, "Загін ельфів", renderer),
            "4" => new SquadVisualizer(clan, "Загін гномів", renderer),
            _ => null
        };

        if (visualizer == null)
        {
            Console.WriteLine("Невірний вибір. Натисніть будь-яку клавішу...");
            Console.ReadKey();
            return;
        }

        Console.Clear();
        visualizer.Display();
        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
        Console.ReadKey();
    }

    private static bool IssueCommandMenu(Clan clan)
    {
        Console.Clear();
        Console.WriteLine($"Клан «{clan.Name}» — віддача команди від Глави клану\n");
        Console.WriteLine("Оберіть цільовий загін:");
        Console.WriteLine("  1 — Загін воїнів");
        Console.WriteLine("  2 — Загін ельфів");
        Console.WriteLine("  3 — Загін гномів");
        Console.Write("\nВаш вибір: ");

        string? squadName = Console.ReadLine() switch
        {
            "1" => "Загін воїнів",
            "2" => "Загін ельфів",
            "3" => "Загін гномів",
            _ => null
        };

        if (squadName == null)
        {
            Console.WriteLine("Невірний вибір загону. Натисніть будь-яку клавішу...");
            Console.ReadKey();
            return false;
        }

        Console.WriteLine("\nОберіть команду:");
        Console.WriteLine("  1 — Вперед");
        Console.WriteLine("  2 — Назад");
        Console.WriteLine("  3 — Битися");
        Console.Write("\nВаш вибір: ");

        ClanCommandType? command = Console.ReadLine() switch
        {
            "1" => ClanCommandType.Forward,
            "2" => ClanCommandType.Backward,
            "3" => ClanCommandType.Fight,
            _ => null
        };

        if (command == null)
        {
            Console.WriteLine("Невірний вибір команди. Натисніть будь-яку клавішу...");
            Console.ReadKey();
            return false;
        }

        Console.Clear();
        clan.Leader.GiveCommand(squadName, command.Value);

        var activeSquads = clan.Squads.Where(s => s.HasActiveUnits).ToList();

        if (activeSquads.Count == 1)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n==========================================");
            Console.WriteLine($"ПЕРЕМОГА КОМАНДИ: {activeSquads[0].Name}");
            Console.WriteLine("==========================================");
            Console.ResetColor();
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб перезапустити гру...");
            Console.ReadKey();
            return true;
        }

        if (activeSquads.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n==========================================");
            Console.WriteLine("УСІ КОМАНДИ ВИЙШЛИ З БОЮ! НІЧИЯ.");
            Console.WriteLine("==========================================");
            Console.ResetColor();
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб перезапустити гру...");
            Console.ReadKey();
            return true;
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
        Console.ReadKey();
        return false;
    }
}

