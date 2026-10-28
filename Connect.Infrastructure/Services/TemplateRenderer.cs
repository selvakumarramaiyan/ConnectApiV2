using Connect.Application.Interfaces.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Connect.Infrastructure.Services
{
    public sealed class TemplateRenderer : ITemplateRenderer
    {
        private static readonly ConcurrentDictionary<string, string> Cache = new();

        public async Task<string> RenderAsync(
            string fileName,
            Dictionary<string, string?> values,
            CancellationToken ct = default)
        {
            // 1. Load (cached after the first read).
            if (!Cache.TryGetValue(fileName, out var content))
            {
                var path = Path.Combine(AppContext.BaseDirectory, "Templates", fileName);
                content = await File.ReadAllTextAsync(path, ct);
                Cache[fileName] = content;
            }

            // 2. HTML files get encoded values; txt files get raw values.
            var isHtml = Path.GetExtension(fileName).Equals(".html", StringComparison.OrdinalIgnoreCase);

            // 3. Replace {{Key}} with the value.
            foreach (var (key, value) in values)
            {
                var text = value ?? string.Empty;
                if (isHtml) text = WebUtility.HtmlEncode(text);

                content = content.Replace("{{" + key + "}}", text, StringComparison.Ordinal);
            }

            return content;
        }
    }
}
