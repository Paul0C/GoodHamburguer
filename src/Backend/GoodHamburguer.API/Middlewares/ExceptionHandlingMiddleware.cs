using GoodHamburguer.Application.Common.Behaviors;
using GoodHamburguer.Application.Common.Results;
using GoodHamburguer.Domain.Orders.Exceptions;

namespace GoodHamburguer.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ItemsNotFoundToOrderException ex)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(Result.Failure(
                new Error(context.Response.StatusCode.ToString(), ex.Message)));
        }
        catch (LimitOneItemPerCategoryException ex)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(Result.Failure(
                new Error(context.Response.StatusCode.ToString(), ex.Message)));
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(Result.Failure(
                new Error(context.Response.StatusCode.ToString(), string.Join(";", ex.Errors.Select(x => x.ErrorMessage)))));
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(Result.Failure(
                new Error(context.Response.StatusCode.ToString(), ex.Message)));
        }
    }
}