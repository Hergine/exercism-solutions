[Flags]
public enum Allergen
{
    None = 0,                   // 0000 (0)
    Eggs = 1 << 0,              // 0001 (1)
    Peanuts = 1 << 1,           // 0010 (2)
    Shellfish = 1 << 2,         // 0100 (4)
    Strawberries = 1 << 3,      // 1000 (8)
    Tomatoes = 1 << 4,         // 10000 (16)
    Chocolate = 1 << 5,       // 100000 (32)
    Pollen = 1 << 6,         // 1000000 (64)
    Cats = 1 << 7,          // 10000000 (128)
    
}

public class Allergies
{
    private readonly int _mask;
    public Allergies(int mask)
    {
        _mask = mask;
    }

    public bool IsAllergicTo(Allergen allergen)
    {
        return (_mask & (int)allergen) != 0;
    }

    public Allergen[] List()
    {
        var list = new List<Allergen>();
        foreach (Allergen allergen in Enum.GetValues(typeof(Allergen)))
        {
            if (IsAllergicTo(allergen))
            {
                list.Add(allergen);
            }
        }
        return list.ToArray();
    
    }
}