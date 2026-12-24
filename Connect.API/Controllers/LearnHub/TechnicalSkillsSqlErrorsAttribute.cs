using Connect.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;

namespace Connect.API.Controllers.LearnHub;

// Translate only known LearnHub errors. The shared handler owns logging and HTTP responses.
[AttributeUsage(AttributeTargets.Class)]
public sealed class TechnicalSkillsSqlErrorsAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not SqlException sql)
            return;

        context.Exception = Translate(sql.Number, sql);
    }

    internal static Exception Translate(int number, Exception original) => number switch
    {
        51200 or 51300 => new UnauthorizedAccessException("Course management access required.", original),
        51101 => new BusinessException("Invalid submodule or parent ID."),
        51102 => new BusinessException("Enter a submodule name of up to 100 characters."),
        51103 or 51304 => new NotFoundException("Active process not found."),
        51104 or 51305 => new NotFoundException("Active module not found under this process."),
        51106 or 51306 => new NotFoundException("Active submodule not found under the selected parents."),
        51301 => new BusinessException("Enter a course title and video ID of up to 100 characters each."),
        51302 => new BusinessException("Invalid course hierarchy or first-video selection."),
        51303 => new BusinessException("A description is required for a submodule video."),
        _ => original
    };
}
