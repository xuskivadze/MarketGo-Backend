namespace ShopNet.ApiResponse
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public ApiResponse(T data, string message = null)
        {
            IsSuccess = true;
            Data = data;
            Message = message;
        }

        public ApiResponse(string message)
        {
            IsSuccess = false;
            Message = message;
        }
    }

}
