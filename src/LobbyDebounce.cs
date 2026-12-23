namespace GTFOBalance;

public sealed class LobbyDebounce
{
    private double due;
    public bool Pending { get; private set; }

    public void Changed(double now, bool differs)
    {
        Pending = differs;
        due = now + 0.5;
    }

    public void Cancel() => Pending = false;

    public bool Take(double now, bool dragging, bool immediate = false)
    {
        if (!Pending || (!immediate && (dragging || now < due))) return false;
        Pending = false;
        return true;
    }
}
