using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AbySalto.Mid.Application.Abstractions.Security;
using AbySalto.Mid.Common;
using AbySalto.Mid.Common.Swagger;
using AbySalto.Mid.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace AbySalto.Mid
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers()
                // Enums as "asc"/"desc" in JSON and in the Swagger schema, rather than 0/1.
                .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "AbySalto", Version = "v1" });

                // Endpoint and DTO descriptions from the /// comments of this project and the Application project.
                foreach (var assembly in new[] { typeof(Program).Assembly, typeof(Application.DependencyInjection).Assembly })
                {
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{assembly.GetName().Name}.xml");
                    if (File.Exists(xmlPath))
                        c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
                }

                // Stable operation ids (the action names) give the generated frontend client readable names,
                // e.g. GetProducts -> useGetProducts.
                c.CustomOperationIds(api => api.ActionDescriptor.RouteValues["action"]);

                // string stays non-nullable and string? nullable, as declared in C#.
                c.SupportNonNullableReferenceTypes();

                // ?page=&pageSize= like the JSON bodies (query binding is case-insensitive either way).
                c.DescribeAllParametersInCamelCase();

                // Swashbuckle ignores validation attributes on record constructor parameters; copy them over.
                c.SchemaFilter<RecordValidationSchemaFilter>();
                c.ParameterFilter<RecordValidationParameterFilter>();

                var bearerScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Paste the accessToken returned by /api/auth/login.",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
                };
                c.AddSecurityDefinition("Bearer", bearerScheme);
                c.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearerScheme] = [] });
            });

            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, CurrentUser>();

            services.AddJwtAuthentication(configuration);
            services.AddFrontendCors(configuration);

            return services;
        }

        public const string FrontendCorsPolicy = "Frontend";

        /// <summary>
        /// Lets the browser frontend (e.g. the Vite dev server) call the API from the origins in Cors:AllowedOrigins.
        /// No credentials are needed: the JWT travels in the Authorization header, not in a cookie.
        /// </summary>
        private static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
        {
            var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

            services.AddCors(options => options.AddPolicy(FrontendCorsPolicy, policy => policy
                .WithOrigins(origins)
                .AllowAnyHeader()
                .AllowAnyMethod()));

            return services;
        }

        private static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                ?? throw new InvalidOperationException("The 'Jwt' configuration section is missing.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    // Keep claim names as issued ("sub", "email") instead of mapping them to long WS-* URIs.
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                        NameClaimType = JwtRegisteredClaimNames.UniqueName,
                    };
                });

            services.AddAuthorization();

            return services;
        }
    }
}
