using DTO;

namespace Services;

public class PlayerService : PlayerDTO
{
    public PlayerService()
    {
        Saldo = 1000;
    }

    public void AddSaldo()
    {
        Saldo += 200;
    }

    public float CheckSaldo()
    {
        return Saldo;
    }

    public bool BuyItem(string _itemName, int _price)
    {
        if (Saldo < _price) { return false; }

        Saldo -= _price;

        if (PlayerInventory.ContainsKey(_itemName)) { PlayerInventory[_itemName] += 1; }
        else { PlayerInventory.Add(_itemName, 1); }

        return true;
    }

    public bool SellItem(string _itemName, int _price)
    {
        if (!PlayerInventory.ContainsKey(_itemName)) { return false; }

        PlayerInventory[_itemName]--;

        if (PlayerInventory[_itemName] <= 0)
        {
            PlayerInventory.Remove(_itemName);
        }

        Saldo += _price;

        return true;

    }

    public bool VerifyInvetoryCount()
    {
        if (PlayerInventory.Count == 0)
        {
            Console.WriteLine("Inventorio Vazio");

            return true;
        }

        return false;
    }

    public void AddInTheInventory(string _itemName, int _value)
    {
        PlayerInventory.Add(_itemName, _value);
    }

    public void RemoveFromInventory(string _itemName)
    {
        PlayerInventory.Remove(_itemName);
    }

    public void LogPlayerInventory()
    {
        foreach (var log in PlayerInventory)
        {
            Console.WriteLine($"{log.Key}: {log.Value}");
        }
    }

    public KeyValuePair<string, int>? GetPlayerItemByIndex(int index)
    {
        var list = PlayerInventory.ToList();

        int realIndex = index - 1;

        if (realIndex >= 0 && realIndex < list.Count)
        {
            return list[realIndex];
        }

        return null;
    }
}