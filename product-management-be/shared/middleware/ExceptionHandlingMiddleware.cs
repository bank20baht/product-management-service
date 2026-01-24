using FluentValidation;
using Shared.ApplicationErrors;
using System.Text.Json;
using Shared.Dto;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http;

namespace Shared.Middleware;

[ExcludeFromCodeCoverage]
public class ExceptionHandlingMiddleware(RequestDelegate next)
{
    private const string APPLICATION_JSON = "application/json";
    private readonly RequestDelegate _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidationExceptionAsync(context, ex);
        }
        catch (NotFoundException ex)
        {
            await HandleNotFoundExceptionAsync(context, ex);
        }
        catch (SqlException ex)
        {
            await HandleDatabaseErrorExceptionAsync(context, ex);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleNotFoundExceptionAsync(HttpContext context, NotFoundException ex)
    {
        context.Response.ContentType = APPLICATION_JSON;
        context.Response.StatusCode = StatusCodes.Status404NotFound;

        var error_detail = new ProblemDetailResponse
        {
            code = $"SME{StatusCodes.Status404NotFound}",
            desc = ex.Message
        };

        var error_object = JsonSerializer.Serialize(new ProblemObjectResponse
        {
            status = error_detail
        });

        return context.Response.WriteAsync(error_object);
    }

    private static Task HandleValidationExceptionAsync(HttpContext context, ValidationException exception)
    {
        context.Response.ContentType = APPLICATION_JSON;
        context.Response.StatusCode = StatusCodes.Status400BadRequest;

        var validateErrors = exception.Errors.Select(e => e.ErrorMessage).ToList();

        var result = JsonSerializer.Serialize(new ProblemBadRequestObjectResponse
        {
            errors = validateErrors
        });

        return context.Response.WriteAsync(result);
    }

    private static Task HandleDatabaseErrorExceptionAsync(HttpContext context, SqlException ex)
    {
        context.Response.ContentType = APPLICATION_JSON;
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var error_detail = new ProblemDetailResponse
        {
            code = $"SME{StatusCodes.Status500InternalServerError}",
            desc = ex.Message
        };

        var error_object = JsonSerializer.Serialize(new ProblemObjectResponse
        {
            status = error_detail
        });

        return context.Response.WriteAsync(error_object);
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = APPLICATION_JSON;
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var error_detail = new ProblemDetailResponse
        {
            code = $"SME{StatusCodes.Status500InternalServerError}",
            desc = ex.Message
        };

        var error_object = JsonSerializer.Serialize(new ProblemObjectResponse
        {
            status = error_detail
        });

        return context.Response.WriteAsync(error_object);
    }
}