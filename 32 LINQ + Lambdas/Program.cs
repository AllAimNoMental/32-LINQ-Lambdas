using System.Windows.Markup;

public class Program
{
    static void Main()
    {
        List<int> damageValues = new() { 10, 25, 5, 40, 15 };
        var FilteredValues = damageValues.Where(x => x > 20).Select(x => x + 5).ToList();

        foreach (var values in FilteredValues)
        {
            Console.WriteLine(values);
        }
    }
}