
using Microsoft.AspNetCore.Http;
using MyRecipeBook.Domain.Repositories;
using MyRecipeBook.Domain.Repositories.Recipe;
using MyRecipeBook.Domain.Services.LoggedUser;
using MyRecipeBook.Exceptions;

namespace MyRecipeBook.Application.UseCases.Recipe.Image;

public class AddUpdateImageCoverUseCase : IAddUpdateImageCoverUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IRecipeReadOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public AddUpdateImageCoverUseCase(
        ILoggedUser loggedUser,
        IRecipeReadOnlyRepository repository,
        IUnitOfWork unitOfWork)
    {
        _loggedUser = loggedUser;
        _repository = repository;   
        _unitOfWork = unitOfWork;
    }
    public async Task Execute(long recipeId, IFormFile file)
    {
        var loggedUser = await _loggedUser.User();

        var recipe = _repository.GetRecipeById(loggedUser, recipeId);

        if (recipe is null)
            throw new KeyNotFoundException(ResourceMessageException.RECIPE_NOT_FOUND);

    }
}
