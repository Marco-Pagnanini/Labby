namespace Menu.Application.Exceptions;

public class CategoryNotEmptyException(Guid categoryId) : Exception($"Category {categoryId} still contains dishes or extras.");
