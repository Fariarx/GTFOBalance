namespace GTFOBalance;

internal static class MenuNavigation
{
    internal static int Step(int current, int direction, int first, int end)
        => first + (current - first + direction + end - first) % (end - first);

    // Nonnegative indices are absolute slider IDs. Negative indices are header controls.
    internal static int Row(int current, int direction, int start, int end, bool host, bool canEdit = true)
    {
        if (!canEdit)
        {
            // Read-only players can inspect each slider but skip editing controls.
            int row = Step(current < 0 ? -1 : current - start, direction, -1, end - start);
            return row < 0 ? -2 : start + row;
        }
        int offset = current < 0 ? current : current - start;
        int next = Step(offset, direction, host ? -3 : -2, end - start);
        return next < 0 ? next : start + next;
    }
}
