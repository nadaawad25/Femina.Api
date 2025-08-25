namespace Femina.Api.Dtos.Shared
{
    public class ApiResponse
    {
        public bool StatusCode { get; set; }
        public string Message { get; set; }
        public int TypeError { get; set; }
        public List<string> Exceptions { get; set; } = new List<string>();

        public object Result { get; set; }
        public ApiResponse(int typeError)
        {
            Message = StatusMessage(typeError);
        }
        public string StatusMessage(int TypeError)
        {
            return TypeError switch
            {
                200 => "Success",
                201 => "Created successfully",
                204 => "No content",
                400 => "Bad request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not found",
                409 => "Conflict",
                422 => "Unprocessable entity",
                500 => "Internal server error",
                502 => "Bad gateway",
                503 => "Service unavailable",
                _ => "Unknown error"
            };
        }
    }
}
