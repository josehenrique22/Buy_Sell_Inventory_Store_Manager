namespace Controller;

using Services;
public class MenuSystem
{

    private PlayerService _playerService = new();
    private StoreServices _storeService = new();

    private readonly bool _menuLoop = true;

    private enum EnumRegisterMenuChoises
    {
        INVENTORY = 1,
        BUY = 2,
        SELL = 3,
        MONEY = 4,
        SALDO = 5,
        CLOSEMENU
    }

    private EnumRegisterMenuChoises _registerMenuChoises = EnumRegisterMenuChoises.INVENTORY;


    public void MenuStart()
    {
        while (_menuLoop)
        {
            Console.WriteLine("Precione o numero correspondente a ação desejada:");
            Console.WriteLine("---- Menu ----");
            Console.WriteLine("Inventory - 1");
            Console.WriteLine("Buy - 2");
            Console.WriteLine("Sell - 3");
            Console.WriteLine("Money - 4");
            Console.WriteLine("Saldo - 5");
            Console.WriteLine("Fechar Menu - \"Qualquer Numero acima de 5\" ");
            Console.WriteLine("---- X ----");

            string? _outputRead = Console.ReadLine();
            if (int.TryParse(_outputRead, out int valueOutput))
            {
                bool playerFlowControl = VerifyPlayerMenuChoise(valueOutput);

                if (!playerFlowControl) { break; }

            }
        }
    }

    private bool VerifyPlayerMenuChoise(int _value)
    {
        _registerMenuChoises = _value switch
        {
            1 => EnumRegisterMenuChoises.INVENTORY,
            2 => EnumRegisterMenuChoises.BUY,
            3 => EnumRegisterMenuChoises.SELL,
            4 => EnumRegisterMenuChoises.MONEY,
            5 => EnumRegisterMenuChoises.SALDO,
            _ => EnumRegisterMenuChoises.CLOSEMENU,
        };

        if (_registerMenuChoises == EnumRegisterMenuChoises.SALDO)
        {
            Console.WriteLine($"Seu Saldo atual: {_playerService.CheckSaldo()}");

            Console.WriteLine("Deseja continuar? y/n");
            string? c = Console.ReadLine();

            if (c != "y") { return false; }
        }

        if (_registerMenuChoises == EnumRegisterMenuChoises.INVENTORY)
        {
            PlayerInventoryCondition();
        }

        if (_registerMenuChoises == EnumRegisterMenuChoises.SELL)
        {
            _playerService.VerifyInvetoryCount();
            SellStoreCondition();

            Console.WriteLine("Deseja continuar no nessa sessão ? (y/n)");
            string? exitItensCondition = Console.ReadLine();

            if (exitItensCondition != "y") { return false; }
        }

        if (_registerMenuChoises == EnumRegisterMenuChoises.BUY)
        {
            BuyStoreCondition();

            Console.WriteLine("Deseja continuar nessa sessão ? (y/n)");
            string? c = Console.ReadLine();

            if (c != "y") { return false; }
        }

        // Proposito de Debug apenas.
        if (_registerMenuChoises == EnumRegisterMenuChoises.SALDO)
        {
            _playerService.AddSaldo();
            Console.WriteLine("Saldo adicionado com sucesso!");
        }


        if (_registerMenuChoises == EnumRegisterMenuChoises.CLOSEMENU)
        {
            return false;
        }

        return true;
    }

    private void PlayerInventoryCondition()
    {
        bool isPlayerInTheInventory = true;

        while (isPlayerInTheInventory)
        {
            _playerService.LogPlayerInventory();
            Thread.Sleep(950);
            Console.WriteLine("Deseja continuar nessa sessão ? (y/n)");
            string? c = Console.ReadLine();

            if (c != "y") { break; }
        }

    }

    private void SellStoreCondition()
    {
        _playerService.LogPlayerInventory();

        bool itensConditionLoop = true;
        while (itensConditionLoop)
        {
            Console.WriteLine("Escolha entre: 1 | 2 | 3");
            string? storeChoise = Console.ReadLine();

            if (int.TryParse(storeChoise, out int _choise))
            {
                var item = _playerService.GetPlayerItemByIndex(_choise);

                if (item != null)
                {
                    bool sucesso = _playerService.SellItem(item.Value.Key, item.Value.Value);

                    if (sucesso)
                    {
                        Console.WriteLine("Item Vendido com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Item invalido");
                    }
                }
                else
                {
                    Console.WriteLine("Item inválido.");
                }

                Console.WriteLine("Deseja continuar no Inventory ? (y/n)");
                string? exitItensCondition = Console.ReadLine();

                if (exitItensCondition != "y") { break; }
            }
        }
    }

    private void BuyStoreCondition()
    {
        bool itensConditionLoop = true;
        while (itensConditionLoop)
        {
            _storeService.LogStoreItens();

            Console.WriteLine("Escolha entre: 1 | 2 | 3");
            string? storeChoise = Console.ReadLine();

            if (int.TryParse(storeChoise, out int _choise))
            {
                var item = _storeService.GetItemByIndex(_choise);

                if (item != null)
                {
                    bool sucesso = _playerService.BuyItem(item.Value.Key, item.Value.Value);

                    if (sucesso)
                    {
                        Console.WriteLine("Item comprado com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Saldo insuficiente!");
                    }
                }
                else
                {
                    Console.WriteLine("Item inválido.");
                }
            }

            Console.WriteLine("\n");
            Console.WriteLine($"Log Player Inventory: ");
            _playerService.LogPlayerInventory();

            Console.WriteLine("Deseja continuar comprando ? (y/n)");
            string? exitItensCondition = Console.ReadLine();

            if (exitItensCondition != "y") { break; }
        }
    }
}