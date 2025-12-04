namespace Areas.Implementation;

public class DarkForrest : Area
{
    private IDictionary<int, string> _forrestEncounters = new Dictionary<int, string>
    {
        {1, "Treasure"},
        {2, "Goblins"},
        {3, "Spooky Encounter"},
        {4, "Herbs"},
        {5, "Skeletons"},
        {6, "Unicorn"}
    };

    private Random _random;
    
    public DarkForrest()
    {
        Description();
        _random = new Random();
    }

    public override void Description()
    {
        Console.WriteLine($"You find yourself in a dark and dense forrest." +
                          $"The trees seems to whisper secrets.");
    }

    public override void RandomEncounter()
    {
        var roll = _random.Next(1, 11);
    }
}