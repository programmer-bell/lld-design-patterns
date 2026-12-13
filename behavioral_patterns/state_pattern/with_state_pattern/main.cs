Console.WriteLine("1. Transitions in state classes");
var stateMachine = new StateVendingMachine();
stateMachine.InsertCoin();
stateMachine.InsertCoin();
stateMachine.SelectItem();
stateMachine.Dispense();

Console.WriteLine();
Console.WriteLine("2. Transitions in context");
var context = new ContextVendingMachine();
context.InsertCoin();
context.SelectItem();
context.Dispense();

// CHANGE REQUEST HANDLING:
// States own accepted actions and their next state, or the context owns a transition
// table. Each model keeps valid transitions separate from unrelated vending actions.

sealed class StateVendingMachine
{
    private IVendingState _state;
    public int Coins { get; private set; }

    public StateVendingMachine()
    {
        _state = new IdleState();
    }

    public void SetState(IVendingState state) => _state = state;
    public void AddCoin() => Coins++;
    public void ResetCoins() => Coins = 0;
    public void InsertCoin() => _state.InsertCoin(this);
    public void SelectItem() => _state.SelectItem(this);
    public void Dispense() => _state.Dispense(this);
}

interface IVendingState
{
    void InsertCoin(StateVendingMachine machine);
    void SelectItem(StateVendingMachine machine);
    void Dispense(StateVendingMachine machine);
}

sealed class IdleState : IVendingState
{
    public void InsertCoin(StateVendingMachine machine)
    {
        machine.AddCoin();
        machine.SetState(new HasMoneyState());
        Console.WriteLine("Coin accepted");
    }
    public void SelectItem(StateVendingMachine machine) =>
        Console.WriteLine("Insert a coin first");
    public void Dispense(StateVendingMachine machine) =>
        Console.WriteLine("Nothing to dispense");
}

sealed class HasMoneyState : IVendingState
{
    public void InsertCoin(StateVendingMachine machine)
    {
        machine.AddCoin();
        Console.WriteLine("Coin accepted");
    }
    public void SelectItem(StateVendingMachine machine)
    {
        machine.SetState(new SelectedState());
        Console.WriteLine("Item selected");
    }
    public void Dispense(StateVendingMachine machine) =>
        Console.WriteLine("Select an item first");
}

sealed class SelectedState : IVendingState
{
    public void InsertCoin(StateVendingMachine machine) =>
        Console.WriteLine("Item already selected");
    public void SelectItem(StateVendingMachine machine) =>
        Console.WriteLine("Item already selected");
    public void Dispense(StateVendingMachine machine)
    {
        Console.WriteLine("Dispensing snack");
        machine.ResetCoins();
        machine.SetState(new IdleState());
    }
}

enum VendingState
{
    Idle,
    HasMoney,
    Selected
}

sealed class ContextVendingMachine
{
    private VendingState _state = VendingState.Idle;

    public void InsertCoin()
    {
        if (_state == VendingState.Idle)
        {
            _state = VendingState.HasMoney;
            Console.WriteLine("Coin accepted");
        }
        else if (_state == VendingState.HasMoney)
        {
            Console.WriteLine("Coin accepted");
        }
    }

    public void SelectItem()
    {
        if (_state == VendingState.HasMoney)
        {
            _state = VendingState.Selected;
            Console.WriteLine("Item selected");
        }
    }

    public void Dispense()
    {
        if (_state == VendingState.Selected)
        {
            Console.WriteLine("Dispensing snack");
            _state = VendingState.Idle;
        }
    }
}
