using Ecom.Core.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Extensions
{
    public static class ResultExtensions
    {
        public static ObjectResult ToProblem(this Result result)
        {
            if (result.IsSuccess)
                throw new InvalidOperationException("Cannot convert success result to a problem");

            var status = result.Error.StatusCode ?? StatusCodes.Status400BadRequest;

            var problem = new ProblemDetails
            {
                Status = status,
                Title = result.Error.Description,
                Type = $"https://httpstatuses.io/{status}"
            };
            problem.Extensions["code"] = result.Error.Code;

            return new ObjectResult(problem) { StatusCode = status };
        }
    }
}
