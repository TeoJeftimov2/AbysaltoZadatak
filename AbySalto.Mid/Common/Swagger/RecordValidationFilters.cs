using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace AbySalto.Mid.Common.Swagger;

/// <summary>
/// Request DTOs are positional records with their validation attributes on the constructor parameters (MVC
/// validates them there, and rejects them on record properties). Swashbuckle only reads attributes from
/// properties, so without these filters the limits MVC enforces wouldn't appear in the Swagger schema.
/// </summary>
internal static class RecordValidation
{
    /// <summary>Validation attributes on the public constructor parameter of <paramref name="type"/> named <paramref name="name"/>.</summary>
    public static IReadOnlyList<ValidationAttribute> GetAttributes(Type type, string name) =>
        type.GetConstructors()
            .SelectMany(c => c.GetParameters())
            .Where(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
            .SelectMany(p => p.GetCustomAttributes<ValidationAttribute>())
            .DistinctBy(a => a.GetType())
            .ToList();

    /// <summary>Applies the attributes to <paramref name="schema"/>. Returns true if one of them is [Required].</summary>
    public static bool Apply(OpenApiSchema schema, IEnumerable<ValidationAttribute> attributes)
    {
        var required = false;
        foreach (var attribute in attributes)
        {
            switch (attribute)
            {
                case RequiredAttribute:
                    required = true;
                    break;
                case RangeAttribute range:
                    schema.Minimum = Convert.ToDecimal(range.Minimum, CultureInfo.InvariantCulture);
                    schema.Maximum = Convert.ToDecimal(range.Maximum, CultureInfo.InvariantCulture);
                    break;
                case StringLengthAttribute length:
                    schema.MaxLength = length.MaximumLength;
                    if (length.MinimumLength > 0)
                        schema.MinLength = length.MinimumLength;
                    break;
                case RegularExpressionAttribute regex:
                    schema.Pattern = regex.Pattern;
                    break;
                case EmailAddressAttribute:
                    schema.Format = "email";
                    break;
            }
        }

        return required;
    }
}

/// <summary>
/// Request and response DTOs of this application. Besides the validation limits, marks a property as required
/// when it can't be null and has no default value, so generated clients (Orval) get non-optional fields for
/// values the API always sends, and optional ones only where they really are optional.
/// </summary>
internal sealed class RecordValidationSchemaFilter : ISchemaFilter
{
    private readonly NullabilityInfoContext _nullability = new();

    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        var type = context.Type;
        if (schema.Properties is null || schema.Properties.Count == 0 || !type.IsClass
            || type.Namespace?.StartsWith("AbySalto.", StringComparison.Ordinal) != true)
            return;

        foreach (var (name, property) in schema.Properties)
        {
            var required = RecordValidation.Apply(property, RecordValidation.GetAttributes(type, name));

            var info = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (info is not null
                && _nullability.Create(info).ReadState == NullabilityState.NotNull
                && !HasDefaultValue(type, name))
                required = true;

            if (required)
                schema.Required.Add(name);
        }
    }

    private static bool HasDefaultValue(Type type, string name) =>
        type.GetConstructors()
            .SelectMany(c => c.GetParameters())
            .Any(p => p.HasDefaultValue && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
}

/// <summary>Query parameters bound from a record, e.g. ProductListRequest.</summary>
internal sealed class RecordValidationParameterFilter : IParameterFilter
{
    public void Apply(OpenApiParameter parameter, ParameterFilterContext context)
    {
        if (context.PropertyInfo?.DeclaringType is not { } type || parameter.Schema is null)
            return;

        if (RecordValidation.Apply(parameter.Schema, RecordValidation.GetAttributes(type, context.PropertyInfo.Name)))
            parameter.Required = true;
    }
}
