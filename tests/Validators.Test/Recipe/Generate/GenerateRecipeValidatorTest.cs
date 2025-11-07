using CommonTestUtilities.Requests;
using FluentAssertions;
using MyRecipeBook.Application.UseCases.Recipe.Generate;
using MyRecipeBook.Domain.ValueObjects;
using MyRecipeBook.Exceptions;
using System.Diagnostics.CodeAnalysis;

namespace Validators.Test.Recipe.Generate;

public class GenerateRecipeValidatorTest
{
    [Fact]
    public void Success()
    {
        var validator = new GenerateRecipeValidator();

        var request =  RequestGenerateRecipeJsonBuilder.Build();

        var response = validator.Validate(request);

        response.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Error_More_Maximus_Ingredient()
    {
        var validator = new GenerateRecipeValidator();

        var request = RequestGenerateRecipeJsonBuilder.Build(count: MyRecipeBookRuleConstants.MAXIMUM_INGREDIENTS_GENERATE_RECIPE + 1);

        var response = validator.Validate(request);

        response.IsValid.Should().BeFalse();
        response.Errors.Should().ContainSingle().And.Contain(e => e.ErrorMessage.Equals(ResourceMessageException.INVALID_NUMBER_INGREDIENTS));
    }

    [Fact]
    public void Error_Duplicated_Ingredients()
    {
        var validator = new GenerateRecipeValidator();

        var request = RequestGenerateRecipeJsonBuilder.Build(count: MyRecipeBookRuleConstants.MAXIMUM_INGREDIENTS_GENERATE_RECIPE - 1);
        request.Ingredients.Add(request.Ingredients[0]);

        var response = validator.Validate(request);

        response.IsValid.Should().BeFalse();
        response.Errors.Should().ContainSingle().And.Contain(e => e.ErrorMessage.Equals(ResourceMessageException.DUPLICATED_INGREDIENTS_IN_LIST));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("            ")]
    [InlineData("")]
    [SuppressMessage("Usage", "xUnit1026:Null should only be used for nullable parameters", Justification = "Because it is an unit test")]
    public void Error_Ingredient_Empty(string ingredient)
    {
        var validator = new GenerateRecipeValidator();

        var request = RequestGenerateRecipeJsonBuilder.Build(count: MyRecipeBookRuleConstants.MAXIMUM_INGREDIENTS_GENERATE_RECIPE - 4);
        request.Ingredients.Add(ingredient);

        var response = validator.Validate(request);

        response.IsValid.Should().BeFalse();
        response.Errors.Should().ContainSingle().And.Contain(e => e.ErrorMessage.Equals(ResourceMessageException.INGREDIENT_EMPTY));
    }

    [Fact]
    public void Error_Ingredient_Not_Following_Pattern()
    {
        var validator = new GenerateRecipeValidator();

        var request = RequestGenerateRecipeJsonBuilder.Build(count: MyRecipeBookRuleConstants.MAXIMUM_INGREDIENTS_GENERATE_RECIPE - 1);
        request.Ingredients.Add("This is an invalid ingredient because is too long");

        var response = validator.Validate(request);

        response.IsValid.Should().BeFalse();
        response.Errors.Should().ContainSingle().And.Contain(e => e.ErrorMessage.Equals(ResourceMessageException.INGREDIENT_NOT_FOLLOWING_PATTERN));
    }
}
