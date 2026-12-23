namespace Menu.Application.Exceptions;

public class CategoryNotEmptyException(Guid categoryId) : Exception($"La categoria {categoryId} contiene ancora piatti o extra.");
