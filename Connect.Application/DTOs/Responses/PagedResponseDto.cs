using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class PagedResponseDto<T>
    {
        public List<GridColumnDto>? Columns { get; set; }   // NEW
        public List<GridActionDto>? Actions { get; set; }   // NEW
        public List<GridFilterDto>? Filters { get; set; }
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, object?>? Totals { get; set; }

        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling((double)TotalCount / PageSize)
                : 0;
    }

    public class GridColumnDto
    {
        /// <summary>camelCase JSON name of the property on the row, e.g. "clientName"</summary>
        public string Field { get; set; } = "";

        public string Header { get; set; } = "";

        /// <summary>text | number | date | boolean | badge</summary>
        public string Type { get; set; } = "text";

        public bool Sortable { get; set; }

        /// <summary>Value Angular sends as ?sortBy=... (must be accepted by the repository)</summary>
        public string? SortKey { get; set; }

        public string? Width { get; set; }

        /// <summary>Angular date pipe format, only for Type = "date"</summary>
        public string? DateFormat { get; set; }

        /// <summary>Only for Type = "badge": cell value -> css class</summary>
        public Dictionary<string, string>? BadgeMap { get; set; }
    }

    /// <summary>One row button/link. Angular calls the parent component method named in Method, passing the row.</summary>
    public class GridActionDto
    {
        public string FieldName { get; set; } = "";

        public string Label { get; set; } = "";

        /// <summary>
        /// button | link | badge | format
        /// </summary>
        public string Type { get; set; } = "button";

        public string Method { get; set; } = "";

        /// <summary>
        /// default | danger | warning
        /// </summary>
        public string Variant { get; set; } = "default";

        public string? Icon { get; set; }

        public ActionHideWhenDto? HideWhen { get; set; }

        public string? CssClass { get; set; }

        public string? Width { get; set; }

        public string? DateFormat { get; set; }
    }

    public class ActionHideWhenDto
    {
        public string Field { get; set; } = "";

        [JsonPropertyName("equals")]   // a C# property named "Equals" would clash with object.Equals
        public object? Value { get; set; }
    }

    public sealed class GridActionRow
    {
        public string FieldName { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Method { get; set; } = string.Empty;

        public string? Variant { get; set; }

        public string? HideWhenField { get; set; }

        public object? HideWhenEquals { get; set; }

        public string? Icon { get; set; }

        public string? CssClass { get; set; }

        public string? Width { get; set; }

        public string? DateFormat { get; set; }
    }

    public class GridFilterRow
    {
        public string Field { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string InputType { get; set; } = string.Empty;
        public string? Format { get; set; }
        public string? DropdownFunction { get; set; }
        public bool IsRequired { get; set; }
        public string? DefaultValue { get; set; }
    }

    public class GridFilterDto
    {
        public string Field { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string InputType { get; set; } = string.Empty;
        public string? Format { get; set; }
        public string? DropdownFunction { get; set; }
        public bool IsRequired { get; set; }
        public string? DefaultValue { get; set; }
    }
}
