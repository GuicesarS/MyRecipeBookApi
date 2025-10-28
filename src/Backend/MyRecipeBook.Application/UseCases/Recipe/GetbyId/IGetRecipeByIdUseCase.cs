using MyRecipeBook.Communication.Responses;

namespace MyRecipeBook.Application.UseCases.Recipe.GetbyId;

public interface IGetRecipeByIdUseCase
{
    Task<ResponseRecipesJson> Execute(long recipeId);
}
