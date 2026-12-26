namespace Menu.Application.Abstractions;

/// <summary>The restaurant of the call we are answering.</summary>
public interface ICurrentTenant
{
    Guid Id { get; }
}
