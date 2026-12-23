namespace Menu.Application.Exceptions;

public class CategoryNotFoundException(Guid categoryId) : Exception($"La categoria {categoryId} non esiste.");
