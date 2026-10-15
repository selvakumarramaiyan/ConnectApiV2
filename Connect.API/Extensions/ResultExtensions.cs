using Connect.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this ServiceResultInfo<T> result)
        {
            return new ObjectResult(result)
            {
                StatusCode = (int)result.StatusCode
            };
        }
    }
}
