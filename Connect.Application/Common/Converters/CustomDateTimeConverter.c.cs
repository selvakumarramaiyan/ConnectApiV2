using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Connect.Application.Common.Converters
{

    public sealed class CustomDateTimeConverter : JsonConverterFactory
    {
        private const string DateFormat = "MM-dd-yyyy hh:mm tt";

        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert == typeof(DateTime) ||
                   typeToConvert == typeof(DateTime?);
        }

        public override JsonConverter CreateConverter( Type typeToConvert, JsonSerializerOptions options)
        {
            return (JsonConverter)Activator.CreateInstance(
                typeof(DateTimeConverter<>).MakeGenericType(typeToConvert))!;
        }

        private sealed class DateTimeConverter<T> : JsonConverter<T>
        {
            public override T Read(
                ref Utf8JsonReader reader,
                Type typeToConvert,
                JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.Null)
                    return default!;

                var value = reader.GetString();

                if (string.IsNullOrWhiteSpace(value))
                    return default!;

                if (DateTime.TryParseExact(
                    value,
                    DateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date))
                {
                    return (T)(object)date;
                }

                // Also accept date-only values.
                if (DateTime.TryParseExact(
                    value,
                    "MM-dd-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date))
                {
                    return (T)(object)date.Date;
                }

                throw new JsonException(
                    $"Invalid date format. Expected {DateFormat}.");
            }

            public override void Write(
                Utf8JsonWriter writer,
                T value,
                JsonSerializerOptions options)
            {
                if (value is null)
                {
                    writer.WriteNullValue();
                    return;
                }

                var date = (DateTime)(object)value;
                writer.WriteStringValue(
                    date.ToString(DateFormat, CultureInfo.InvariantCulture));
            }
        }
    }

}
