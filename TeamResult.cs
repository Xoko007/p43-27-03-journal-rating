// ГОТОВЫЙ КЛАСС: результаты одной команды за дни практики. Этот файл НЕ МЕНЯТЬ.

public class TeamResult
{
    public int Team { get; }          // номер команды
    public string Members { get; }    // состав команды
    public int[] Days { get; }        // балл команды за каждый день практики

    public TeamResult(int team, string members, int[] days)
    {
        Team = team;
        Members = members;
        Days = days;
    }
}
