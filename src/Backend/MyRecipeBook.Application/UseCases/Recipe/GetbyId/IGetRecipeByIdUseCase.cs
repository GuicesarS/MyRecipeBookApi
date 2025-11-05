using MyRecipeBook.Communication.Responses;

namespace MyRecipeBook.Application.UseCases.Recipe.GetbyId;

public interface IGetRecipeByIdUseCase
{
    Task<ResponseRecipeJson> Execute(long recipeId);
}
