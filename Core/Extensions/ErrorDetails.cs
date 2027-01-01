using System.Collections.Generic;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace Core.Extensions
{
    public class ErrorDetails
    {
        private static readonly JsonSerializerOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        public string Message { get; set; }
        public int StatusCode { get; set; }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this, GetType(), Options);
        }
    }

    public class ValidationErrorDetails : ErrorDetails
    {
        public IEnumerable<ValidationError> Errors { get; set; }
    }

    public record ValidationError(string PropertyName, string ErrorMessage);
}
