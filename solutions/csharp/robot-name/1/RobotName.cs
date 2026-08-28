public class Robot
{

    private static readonly Random _random = new Random();
    private static readonly HashSet<string> _usedNames = new HashSet<string>();

    private string? _name;
    public string Name
    {
        get
        {
            if(_name == null)
            {
                _name = GenerateUniqueName();
            }
            return _name;
        }
    }

    public void Reset()
    {
        _name = null;
    }

    public static string GenerateUniqueName()
    {
        //26 * 26 * 10 * 10 *10 = 676,000 total possible names
        if(_usedNames.Count >= 676000)
        {
            throw new InvalidOperationException("All possible robot names are currently in use.");
        }

        string candidate;

        do
        {
            char letter1 = (char)_random.Next('A', 'Z' + 1);
            char letter2 = (char) _random.Next('A', 'Z' + 1);
            int numbers = _random.Next(0, 1000);

            candidate = $"{letter1}{letter2}{numbers:D3}";
        }
        while(!_usedNames.Add(candidate));

        return candidate;
    }
}