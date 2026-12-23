using Menu.Model;

namespace Menu.Application.Models;

public record CategoryMenu(Guid Id, string Name, IEnumerable<Dish> Dishes, IEnumerable<Extra> Extras);
