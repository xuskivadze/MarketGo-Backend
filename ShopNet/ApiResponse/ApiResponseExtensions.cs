using Microsoft.AspNetCore.Mvc;
using ShopNet.ApiResponse;

namespace ShopNet.Helpers
{
    public static class ApiResponseExtensions
    {
        public static OkObjectResult ToOkResponse<T>(this T data, string message = null)
        {
            return new OkObjectResult(new ApiResponse<T>(data, message));
        }

        public static NotFoundObjectResult ToNotFoundResponse(this string message)
        {
            return new NotFoundObjectResult(new ApiResponse<object>(message));
        }

        public static BadRequestObjectResult ToBadRequestResponse(this string message)
        {
            return new BadRequestObjectResult(new ApiResponse<object>(message));
        }
    }
}