
using FileTypeChecker.Extensions;
using FileTypeChecker.Types;
using Microsoft.AspNetCore.Http;
using MyRecipeBook.Domain.Extensions;
using MyRecipeBook.Domain.Repositories;
using MyRecipeBook.Domain.Repositories.Recipe;
using MyRecipeBook.Domain.Services.LoggedUser;
using MyRecipeBook.Exceptions;
using MyRecipeBook.Exceptions.ExceptionsBase;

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

        var fileStream = file.OpenReadStream();

        if(fileStream.Is<JointPhotographicExpertsGroup>().IsFalse() && fileStream.Is<PortableNetworkGraphic>().IsFalse())
        {
            throw new ErrorOnValidationException([ResourceMessageException.ONLY_IMAGES_ACCEPTED]);
        }

    }
}
