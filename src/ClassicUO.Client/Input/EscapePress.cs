#nullable enable

namespace ClassicUO.Input;

/// <summary>
/// Whether something already answered the Escape key being pressed, such as a target cursor that it canceled, so a macro
/// on the same key doesn't open a window as well.
/// </summary>
internal static class EscapePress
{
    private static uint _usedAt;

    /// <summary>Whether this press was used. A press is handled within one frame, so the time tells it from the next one.</summary>
    public static bool IsUsed => _usedAt != 0 && _usedAt == Time.Ticks;

    public static void Use() => _usedAt = Time.Ticks;
}
