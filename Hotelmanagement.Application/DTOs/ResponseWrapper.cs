namespace Hotelmanagement.Application.DTOs
{
    public class ResponseWrapper<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string>? Errors { get; set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public ResponseWrapper() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

        public ResponseWrapper(string message)
        {
            Success = false;
            Message = message;
        }
        public ResponseWrapper(T? data, string message, bool success)
        {
            Success = success;
            Data = data;
            Message = message;
        }
        public ResponseWrapper(T? data, string message)
        {
            Success = true;
            Data = data;
            Message = message;
        }

        // Static Helpers (The "Clean" way to return from Services)
        //public static ResponseWrapper<T> SuccessResponse(T data, string message = "Success")
        //    => new ResponseWrapper<T> { Success = true, Data = data, Message = message };

        //public static ResponseWrapper<T> ErrorResponse(string message, List<string>? errors = null)
        //    => new ResponseWrapper<T> { Success = false, Message = message, Errors = errors };
    }

    //public class BulkResponseWrapper<T> : ResponseWrapper<T>
    //{
    //    public int AffectedRecords { get; set; }
    //    public List<string>? Errors { get; set; }

    //    public BulkResponseWrapper(T? data, string message, int affectedRecords, List<string>? errors = null)
    //        : base(data, message, affectedRecords == 0)
    //    {
    //        AffectedRecords = affectedRecords;
    //        Errors = errors;
    //    }

    //    public BulkResponseWrapper(string message, List<string> errors)
    //        : base(message)
    //    {
    //        Errors = errors;
    //        AffectedRecords = 0;
    //    }
    //}
}
