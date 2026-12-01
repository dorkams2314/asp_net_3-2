using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace asp_net_3_2.OpenApi;

internal sealed class ApiVersionDropdownOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var parameter = operation.Parameters?.OfType<OpenApiParameter>()
            .SingleOrDefault(parameter => parameter is { Name: "api-version", In: ParameterLocation.Query });
        if (parameter is null || context.ApiDescription.ApiVersion is not { } version)
        {
            return;
        }

        var value = version.ToString("VV");
        parameter.Required = true;
        parameter.Schema = new OpenApiSchema
        {
            Type = JsonSchemaType.String,
            Enum = [JsonValue.Create(value)],
            Default = JsonValue.Create(value)
        };
    }
}
