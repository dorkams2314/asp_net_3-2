using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace asp_net_3_2.OpenApi;

internal sealed class VersionedSwaggerOptions(IApiVersionDescriptionProvider versions)
    : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in versions.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = "AutoFix API",
                Version = description.ApiVersion.ToString("VV")
            });
        }

        options.OperationFilter<ApiVersionDropdownOperationFilter>();
    }
}
