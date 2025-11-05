namespace MyRecipeBook.Domain.Repositories.Recipe;

public interface IRecipeUpdateOnlyRepository
{
    Task<Entities.Recipe?> GetRecipeById(Entities.User user, long recipeId);
    void Update(Entities.Recipe recipe);
}
