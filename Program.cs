using System.Globalization;

class Program
{
    // 1) Средний балл команды за все дни (t.Days). Если дней нет — 0.
    // Пример: 95, 93, 90, 97, 100, 97 → 95,33…
    static double Average(TeamResult t)
    {
        if (t.Days.Length == 0) return 0;
        int sum = 0;
        foreach (int score in t.Days)
            sum += score;
        return (double)sum / t.Days.Length;
    }

    // 2) Отсортируйте массив teams прямо на месте: по убыванию среднего балла (Average),
    //    при равном среднем — по возрастанию номера команды.
    //    Сортировку напишите сами (например, пузырьком); Array.Sort и LINQ не используйте.
    static void SortByAverage(TeamResult[] teams)
    {
        for (int pass = 0; pass < teams.Length - 1; pass++)
            for (int i = 0; i < teams.Length - 1 - pass; i++)
            {
                double left = Average(teams[i]);
                double right = Average(teams[i + 1]);
                if (left < right || (left == right && teams[i].Team > teams[i + 1].Team))
                {
                    TeamResult temp = teams[i];
                    teams[i] = teams[i + 1];
                    teams[i + 1] = temp;
                }
            }
    }

    // 3) Места в рейтинге для уже отсортированного массива: places[i] — место команды teams[i].
    //    Обычно место = i + 1, но у команд с одинаковым средним место общее,
    //    а следующая команда получает место по своему номеру в списке.
    // Пример: средние 95, 90, 90, 85 → места 1, 2, 2, 4
    static int[] Places(TeamResult[] teams)
    {
        int[] places = new int[teams.Length];
        for (int i = 0; i < teams.Length; i++)
        {
            if (i > 0 && Average(teams[i]) == Average(teams[i - 1])) places[i] = places[i - 1];
            else places[i] = i + 1;
        }
        return places;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU"); // дробная часть через запятую

        TeamResult[] teams = OurGroup.Teams;

        Check("Average(команда 1)", Average(teams[0]), 95.33);
        Check("Average(команда 6)", Average(teams[5]), 90);
        Check("Average(нет дней)", Average(new TeamResult(9, "—", new int[0])), 0);

        TeamResult[] small =
        {
            new TeamResult(5, "А", new[] { 80 }),
            new TeamResult(2, "Б", new[] { 80 }),
            new TeamResult(9, "В", new[] { 90 }),
        };
        SortByAverage(small);
        Check("SortByAverage(5: 80, 2: 80, 9: 90)", TeamNumbers(small), "9, 2, 5");

        SortByAverage(teams);
        Check("SortByAverage(группа)", TeamNumbers(teams), "1, 4, 6, 7, 2, 5, 3");

        Check("Places(группа)", string.Join(", ", Places(teams)), "1, 2, 3, 3, 5, 6, 7");
        TeamResult[] equal =
        {
            new TeamResult(1, "А", new[] { 70 }),
            new TeamResult(2, "Б", new[] { 70 }),
            new TeamResult(3, "В", new[] { 70 }),
        };
        Check("Places(три равных)", string.Join(", ", Places(equal)), "1, 1, 1");
        Check("Places(пусто)", string.Join(", ", Places(new TeamResult[0])), "");

        Console.WriteLine();
        Console.WriteLine($"Рейтинг команд группы {OurGroup.Name}:");
        int[] places = Places(teams);
        for (int i = 0; i < teams.Length; i++)
        {
            string place = i < places.Length ? places[i].ToString() : "?";
            Console.WriteLine($"{place}. Команда {teams[i].Team} ({teams[i].Members}): {Math.Round(Average(teams[i]), 1)}");
        }
    }

    static string TeamNumbers(TeamResult[] teams)
    {
        string[] numbers = new string[teams.Length];
        for (int i = 0; i < teams.Length; i++) numbers[i] = teams[i].Team.ToString();
        return string.Join(", ", numbers);
    }

    static void Check(string what, double result, double expected)
    {
        string status = Math.Abs(result - expected) < 0.005 ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {Math.Round(result, 2)}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
