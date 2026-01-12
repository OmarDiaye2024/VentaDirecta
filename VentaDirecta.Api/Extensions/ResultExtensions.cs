using Microsoft.AspNetCore.Mvc;
using VentaDirecta.Application.Common;

namespace VentaDirecta.Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result, ControllerBase controller)
    {
        if (result == null) return controller.StatusCode(500);

        if (result.IsSuccess)
            return controller.NoContent();

        return controller.BadRequest(new { error = result.Error });
    }

    public static IActionResult ToActionResult<T>(this Result<T> result, ControllerBase controller, Func<T, IActionResult>? onSuccess = null)
    {
        if (result == null) return controller.StatusCode(500);

        if (result.IsSuccess)
        {
            if (onSuccess != null && result.Value != null)
                return onSuccess(result.Value);

            if (result.Value != null)
                return controller.Ok(result.Value);

            return controller.NoContent();
        }

        return controller.BadRequest(new { error = result.Error });
    }
}