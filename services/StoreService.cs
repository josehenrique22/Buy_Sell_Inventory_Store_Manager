namespace Services;

using DTO;
public class StoreServices : StoreDTO
{
    public void LogStoreItens()
    {
        foreach (var log in ItensLoja)
        {
            Console.WriteLine($"{log.Key}: {log.Value}");
        }
    }

    public KeyValuePair<string, int>? GetItemByIndex(int index)
    {
        var list = ItensLoja.ToList();

        int realIndex = index - 1;

        if (realIndex >= 0 && realIndex < list.Count)
        {
            return list[realIndex];
        }

        return null;
    }
}