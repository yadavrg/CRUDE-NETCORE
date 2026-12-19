using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class ModelValidations
    {
    }
    public class ifOneIsRequiredAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public ifOneIsRequiredAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ErrorMessage = ErrorMessageString;
            var currentValue = (string)value;

            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);

            if (property == null)
                throw new ArgumentException("Property with this name not found");

            var comparisonValue = (string)property.GetValue(validationContext.ObjectInstance);

            if (string.IsNullOrEmpty(currentValue) && string.IsNullOrEmpty(comparisonValue))
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
    }

}
