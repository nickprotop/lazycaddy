// -----------------------------------------------------------------------
// LazyCaddy - the single source of palette commands. Holds registered commands
// and maps key combos to commands. The palette itself does the searching.
//
// Pure (no UI/HTTP) so it's unit-testable.
// -----------------------------------------------------------------------

namespace LazyCaddy.Services;

public sealed class CommandRegistry
{
    private readonly List<Command> _commands = new();
    private readonly HashSet<string> _ids = new(StringComparer.Ordinal);
    private readonly Dictionary<(ConsoleKey, ConsoleModifiers), Command> _keyMap = new();

    /// <summary>Register a command. Ids are stable handles and must be unique.</summary>
    public void Register(Command command)
    {
        if (!_ids.Add(command.Id))
            throw new InvalidOperationException($"Duplicate command id '{command.Id}'.");
        _commands.Add(command);
        if (command.KeyCombo is { } k)
            _keyMap[(k.Key, k.Modifiers)] = command;
    }

    public IReadOnlyList<Command> All => _commands;

    /// <summary>Look up a command bound to a key combo; null if none.</summary>
    public Command? FindByKey(ConsoleKey key, ConsoleModifiers modifiers)
        => _keyMap.TryGetValue((key, modifiers), out var c) ? c : null;
}
