using MyRecipeBook.Communication.Responses;

namespace MyRecipeBook.Application.UseCases.Recipe.GetbyId;

public interface IGetRecieByIdUseCase
{
    Task<ResponseRecipesJson> Execute(long recipeId);
}
