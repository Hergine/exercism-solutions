public class HighScores
{
    public List<int> List {get; }
    public HighScores(List<int> list)
    {
        List = list;
    }

    public List<int> Scores()=> List;

    public int Latest() => List.ElementAt(List.Count() -1);

    public int PersonalBest() => List.Max();
    

    public List<int> PersonalTopThree() => List.OrderByDescending(l => l).Take(3).ToList<int>();
}