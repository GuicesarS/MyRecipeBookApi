using MyRecipeBook.Domain.Dtos;

namespace MyRecipeBook.Domain.Repositories.Recipe;

public interface IRecipeReadOnlyRepository
{
    Task<IList<Entities.Recipe>> Filter(Entities.User user, FilterRecipesDTO filters);
    Task<Entities.Recipe?> GetRecipeById(Entities.User user, long recipeId);
    Task<IList<Entities.Recipe>> GetForDashboard(Entities.User user);
}
