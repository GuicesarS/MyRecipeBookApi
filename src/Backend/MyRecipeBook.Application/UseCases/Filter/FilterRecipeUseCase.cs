using AutoMapper;
using Microsoft.Extensions.Options;
using MyRecipeBook.Application.UseCases.Recipe.Filter;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Communication.Responses;
using MyRecipeBook.Domain.Extensions;
using MyRecipeBook.Domain.Services.LoggedUser;
using MyRecipeBook.Exceptions.ExceptionsBase;

namespace MyRecipeBook.Application.UseCases.Filter;

public class FilterRecipeUseCase : IFilterRecipeUseCase
{
    private readonly IMapper _mapper;
    private readonly ILoggedUser _logger;

    public FilterRecipeUseCase(IMapper mapper, ILoggedUser loggedUser)
    {
        _mapper = mapper;
        _logger = loggedUser;
    }

    public async Task<ResponseRecipesJson> Execute(RequestFilterRecipeJson request)
    {
        Validate(request);

        var loggedUser = await _logger.User();

        return new ResponseRecipesJson
        {
            Recipes = []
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
