using System.Text.Json.Serialization;

namespace Logix.Application.Wrapper
{
    public class DtRequest
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        [JsonPropertyName("search[value]")]
        public string searchValue { get; set; }
    }
}
