using System.Text.Json.Serialization;

namespace DataObject
{
    /// <summary>Custom API response contract (same shape as Health_360: Success + Message, StatusCode is not serialized).</summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        [JsonIgnore]
        public int StatusCode { get; set; }

        public static ApiResponse<T> SuccessResponse(T data, string message = "")
        {
            return new ApiResponse<T> { Success = true, Message = message, Data = data };
        }

        public static ApiResponse<T> FailureResponse(string message)
        {
            return new ApiResponse<T> { Success = false, Message = message };
        }
    }
}
