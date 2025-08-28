namespace todolist.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }

        public ApiResponse() { }

        public ApiResponse(bool success, T data = default, string message = "", string error = "")
        {
            Success = success;
            Data = data;
            Message = message;
            Error = error;
        }
    }
}
