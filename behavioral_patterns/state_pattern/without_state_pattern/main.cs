var machine = new VendingMachine();
machine.InsertCoin();
machine.InsertCoin();
machine.SelectItem();
machine.Dispense();

// CHANGE REQUEST:
// Add sold-out and maintenance states. The current InsertCoin, SelectItem, and
// Dispense methods need branching for every valid state, and transitions can drift
// across methods or be forgotten in one action.

sealed class VendingMachine
{
    private string _state = "idle";
    private int _coins;

    public void InsertCoin()
    {
        if (_state == "idle")
        {
            _coins++;
            _state = "hasMoney";
            Console.WriteLine("Coin accepted");
        }
        else if (_state == "hasMoney")
        {
            _coins++;
            Console.WriteLine("One more coin accepted");
        }
    }

    public void SelectItem()
    {
        if (_state == "hasMoney")
        {
            _state = "selected";
            Console.WriteLine("Item selected");
        }
    }

    public void Dispense()
    {
        if (_state == "selected")
        {
            Console.WriteLine("Dispensing snack");
            _coins = 0;
            _state = "idle";
        }
    }
}
