namespace Menu.Application.Exceptions;

public class CategoryNotFoundException(Guid categoryId) : Exception($"Category {categoryId} does not exist.");
