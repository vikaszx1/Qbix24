namespace QbixAssets24.Models;

// Common statuses used across all forms in the application.
// Same statuses apply to every entity that has a status field.
// Order matters — transitions can only move forward, never backward.
public static class WorkflowStatus
{
    public const string Draft     = "Draft";
    public const string Pending   = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Posted    = "Posted";

    // Defines the allowed forward-only order.
    // A status can only transition to a status that appears later in this list.
    private static readonly List<string> Order = new()
    {
        Draft, Pending, Confirmed, Posted
    };

    // Returns true only if 'to' comes after 'from' in the order above.
    // No backward transitions allowed — once a status is set it cannot go back.
    public static bool IsValidTransition(string from, string to)
    {
        var fromIndex = Order.IndexOf(from);
        var toIndex   = Order.IndexOf(to);

        if (fromIndex == -1 || toIndex == -1) return false;
        return toIndex > fromIndex;
    }
}
