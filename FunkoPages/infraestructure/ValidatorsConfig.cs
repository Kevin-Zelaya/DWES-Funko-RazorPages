using FluentValidation;

public static class ValidatorsCOnfig
{
    public static void AddValidators(this WebApplicationBuilder builder)
    {
        builder.Services.AddValidatorsFromAssemblyContaining<FunkoValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<LoginInputValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<RegistroInputValidator>();
    }
}