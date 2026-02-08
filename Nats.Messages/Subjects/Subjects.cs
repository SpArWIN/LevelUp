namespace Nats.Messages.Subjects;

/// <summary>
/// Темы.
/// </summary>
public static class Subjects
{
    /// <summary>
    /// Subject команды создания задачи.
    /// </summary>
    public const string TaskCommandCreate = "tasks.cmd.create";
    
    /// <summary>
    /// Subject события создания задачи.
    /// </summary>
    public const string TasksEventCreated = "tasks.evt.eventd.created";
    
    /// <summary>
    /// Subject-фильтр всех событий задач.
    /// </summary>
    public const string TasksEvtAll = "tasks.evt.*";
    
    /// <summary>
    /// Фильтр всех комманд.
    /// </summary>
    public const string TasksCommandAll = "tasks.cmd*";
    
}