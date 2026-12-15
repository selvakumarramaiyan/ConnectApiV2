using Connect.Application.DTOs.Responses;
using System.Net;

namespace Connect.Application.Common.Models
{
    public sealed class ServiceResultInfo<T>
    {
        public T? Data { get; private init; }
        public bool Success { get; private init; }
        public string Message { get; private init; } = string.Empty;
        public HttpStatusCode StatusCode { get; private init; }
        public IReadOnlyList<string> Errors { get; private init; } = [];

        private ServiceResultInfo() { }

        public static ServiceResultInfo<T> SuccessResult(string message, T data, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            return new ServiceResultInfo<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = statusCode
            };
        }

        public static ServiceResultInfo<T> ErrorResult(string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest, IEnumerable<string>? errors = null)
        {
            return new ServiceResultInfo<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode
            };
        }
    }

    //Production Specific Result
    public sealed class ProductionWriteResult
    {
        public HttpStatusCode StatusCode { get; init; }
        public string Message { get; init; } = string.Empty;
        public ProductionUpsertResponseDto? Data { get; init; }

        public bool IsSuccess =>
            (int)StatusCode >= 200 && (int)StatusCode < 300;

        public static ProductionWriteResult Success(int productionId, bool isCreated, string operation)
        => new()
        {
            StatusCode = isCreated
                ? HttpStatusCode.Created
                : HttpStatusCode.OK,
            Message = isCreated
                ? "Production created successfully."
                : "Production updated successfully.",
            Data = new ProductionUpsertResponseDto
            {
                ProductionId = productionId,
                IsCreated = isCreated,
                Operation = operation
            }
        };

        public static ProductionWriteResult Failure(HttpStatusCode statusCode, string message)
        => new()
        {
            StatusCode = statusCode,
            Message = message
        };
    }
}
