using AutoMapper;
using Microsoft.Extensions.Options;
using MyRecipeBook.Application.UseCases.Recipe.Filter;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Communication.Responses;
using MyRecipeBook.Domain.Extensions;
using MyRecipeBook.Domain.Repositories.Recipe;
using MyRecipeBook.Domain.Services.LoggedUser;
using MyRecipeBook.Exceptions.ExceptionsBase;

namespace MyRecipeBook.Application.UseCases.Filter;

public class FilterRecipeUseCase : IFilterRecipeUseCase
{
    private readonly IMapper _mapper;
    private readonly ILoggedUser _logger;
    private readonly IRecipeReadOnlyRepository _repository;

    public FilterRecipeUseCase(
        IMapper mapper, 
        ILoggedUser loggedUser,
        IRecipeReadOnlyRepository repository)
    {
        _mapper = mapper;
        _logger = loggedUser;
        _repository = repository;
    }

    public async Task<ResponseRecipesJson> Execute(RequestFilterRecipeJson request)
    {
        Validate(request);

        var loggedUser = await _logger.User();

        var filters = new Domain.Dtos.FilterRecipesDTO
        {
           RecipeTitle_Ingredient = request.RecipeTitle_Ingredient,
           CookingTimes = request.CookingTimes.Distinct().Select(c => (Domain.Enums.CookingTime)c).ToList(),
           Difficulties = request.Difficulties.Distinct().Select(c => (Domain.Enums.Difficulty)c).ToList(),
           DishTypes = request.DishTypes.Distinct().Select(c => (Domain.Enums.DishType)c).ToList()
        };

        var recipes = await _repository.Filter(loggedUser, filters);

        return new ResponseRecipesJson
        {
            Recipes = _mapper.Map<List<ResponseShortRecipeJson>>(recipes)
        };
    }

    private void Validate(RequestFilterRecipeJson request)
    {
        var validator = new FilterRecipeValdiator();

        var result = validator.Validate(request);

        if(result.IsValid.IsFalse())
        {
            var errorMessage = result.Errors.Select(e => e.ErrorMessage).Distinct().ToList();

            throw new ErrorOnValidationException(errorMessage);
        }
    }
}
