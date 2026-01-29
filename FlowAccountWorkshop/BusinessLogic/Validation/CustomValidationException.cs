using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FlowAccountWorkshop.BusinessLogic.Validation
{
    public class CustomValidationException(List<string> errors) : ValidationException("Validation failed.")
    {
        public List<string> Errors { get; } = errors;
    }
}