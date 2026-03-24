// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Custom exception for validation errors
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Shared.Common.Exceptions;

/// <summary>
/// Exception thrown when data doesn't pass validation rules.
/// For example, when an email address is in the wrong format, or a required field is missing.
/// This helps collect all validation errors and report them together.
/// </summary>
public class ValidationException : Exception
{
    /// <summary>
    /// Dictionary of validation errors.
    /// Key is the field name, Value is a list of error messages for that field.
    /// </summary>
    /// <example>
    /// Errors["Email"] = new[] { "Email is required", "Email format is invalid" }
    /// Errors["PhoneNumber"] = new[] { "Phone number must be 10 digits" }
    /// </example>
    public IDictionary<string, string[]> Errors { get; }

    /// <summary>
    /// Creates a new ValidationException with no specific errors.
    /// Used for general validation failures.
    /// </summary>
    public ValidationException()
        : base("One or more validation errors occurred")
    {
        Errors = new Dictionary<string, string[]>();
    }

    /// <summary>
    /// Creates a new ValidationException with a collection of validation errors.
    /// This is the most common way to use this exception.
    /// </summary>
    /// <param name="errors">Dictionary of field names and their error messages</param>
    /// <example>
    /// var errors = new Dictionary&lt;string, string[]&gt;
    /// {
    ///     { "Email", new[] { "Email is required" } },
    ///     { "FirstName", new[] { "First name must be at least 2 characters" } }
    /// };
    /// throw new ValidationException(errors);
    /// </example>
    public static ValidationException(IDictionary<string, string[]> errors)
        : base("Validation failed")
    {
        Errors = errors;
    }
}
