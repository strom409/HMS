using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Application.Validators
{
    // Custom Validation Attributes (in a separate file or in the DTO class)
    public class AllowedExtensionsAttribute(string[] extensions) : ValidationAttribute
    {
        private readonly string[] _extensions = extensions;

        public override bool IsValid(object? value)
        {
            if (value == null) return true; // Allow null values

            IFormFile file = (IFormFile)value;
            var extension = Path.GetExtension(file.FileName).ToLower();
            return _extensions.Contains(extension);
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must have one of the following extensions: {string.Join(", ", _extensions)}";
        }
    }

    public class MaxFileSizeAttribute(int maxSize) : ValidationAttribute
    {
        private readonly int _maxSize = maxSize;

        public override bool IsValid(object? value)
        {
            if (value == null) return true; // Allow null values

            IFormFile file = (IFormFile)value;
            return file.Length <= _maxSize;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be less than {_maxSize / (1024 * 1024)} MB";
        }
    }

}
