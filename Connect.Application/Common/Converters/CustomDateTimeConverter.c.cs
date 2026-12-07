using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Connect.Application.Common.Converters
{
    public class CustomDateTimeConverter : JsonConverter<DateTime?>
    {
        private const string DateFormat = "MM-dd-yyyy hh:mm tt";

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();
            return string.IsNullOrWhiteSpace(value) ? null : DateTime.ParseExact(value, DateFormat, CultureInfo.InvariantCulture);
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteStringValue(value.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
            else
                writer.WriteNullValue();
        }
    }
}
