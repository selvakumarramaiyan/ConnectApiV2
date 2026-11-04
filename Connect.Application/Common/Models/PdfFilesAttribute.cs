using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.Common.Models
{

    // Keeps IFormFile out of the Application project.
    public class ClientFileDto
    {
        public required string FileName { get; set; }
        public required Stream Content { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class PdfFilesAttribute : ValidationAttribute
    {
        public bool Required { get; set; } = true;
        public int MaxMegabytes { get; set; } = 20;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var files = value switch
            {
                IFormFile single => new List<IFormFile> { single },
                IEnumerable<IFormFile> many => many.ToList(),
                _ => new List<IFormFile>()
            };

            if (files.Count == 0)
            {
                return Required
                    ? new ValidationResult("Please select at least one PDF to upload.")
                    : ValidationResult.Success;
            }

            foreach (var file in files)
            {
                if (!string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    return new ValidationResult("Invalid file format. Please upload only .pdf files.");
                }

                if (file.Length == 0 || file.Length > MaxMegabytes * 1024L * 1024L)
                {
                    return new ValidationResult($"Each file must be between 1 byte and {MaxMegabytes} MB.");
                }
            }

            return ValidationResult.Success;
        }

      
    }
    public class ClientFileStreamDto
    {
        public required Stream Content { get; set; }
        public required string FileName { get; set; }
    }
}
