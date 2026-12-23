namespace Challenge.Domain.Common;

/// <summary>
/// Базовый класс сущностей предметной области. Domain ни от чего не зависит:
/// ни от ASP.NET, ни от базы данных.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
}
