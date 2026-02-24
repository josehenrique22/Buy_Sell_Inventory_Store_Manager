namespace DTO;
public class PlayerDTO
{
    protected float Saldo {get; set;}
    protected Dictionary<String, int> PlayerInventory {get; set;} = [];
    protected List<float> LogExpends {get; set;} = [];
}