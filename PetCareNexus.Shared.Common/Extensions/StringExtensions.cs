// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Extension methods for string operations
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using System.Text.RegularExpressions;

namespace PetCareNexus.Shared.Common.Extensions;

/// <summary>
/// Extension methods that add helpful functionality to string objects.
/// These make working with text easier throughout the application.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Checks if a string is null, empty, or contains only whitespace.
    /// This is a more thorough check than just checking for null or empty.
    /// </summary>
    /// <param name="value">The string to check</param>
    /// <returns>True if the string has no useful content, false otherwise</returns>
    /// <example>
    /// string name = "   ";
    /// if (name.IsNullOrWhiteSpace())
    /// {
    ///     // This will be true because the string only has spaces
    /// }
    /// </example>
    public static bool IsNullOrWhiteSpace(this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    /// <summary>
    /// Checks if a string has actual content (not null, empty, or just spaces).
    /// This is the opposite of IsNullOrWhiteSpace.
    /// </summary>
    /// <param name="value">The string to check</param>
    /// <returns>True if the string has content, false otherwise</returns>
    public static bool HasValue(this string? value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    /// <summary>
    /// Validates if a string is a properly formatted email address.
    /// Uses a regular expression pattern to check the email format.
    /// </summary>
    /// <param name="email">The email address to validate</param>
    /// <returns>True if the email format is valid, false otherwise</returns>
    /// <example>
    /// string email = "john@example.com";
    /// if (email.IsValidEmail())
    /// {
    ///     // Email format is correct
    /// }
    /// </example>
    public static bool IsValidEmail(this string? email)
    {
        if (email.IsNullOrWhiteSpace())
            return false;

        try
        {
            // Regular expression pattern that matches valid email formats
            var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern, RegexOptions.IgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Converts a string to title case (first letter of each word capitalized).
    /// Example: "john doe" becomes "John Doe"
    /// </summary>
    /// <param name="value">The string to convert</param>
    /// <returns>The string in title case</returns>
    public static string ToTitleCase(this string? value)
    {
        if (value.IsNullOrWhiteSpace())
            return string.Empty;

        var textInfo = System.Globalization.CultureInfo.CurrentCulture.TextInfo;
        return textInfo.ToTitleCase(value.ToLower());
    }

    /// <summary>
    /// Removes all non-numeric characters from a string.
    /// Useful for cleaning phone numbers.
    /// </summary>
    /// <param name="value">The string to clean</param>
    /// <returns>String containing only numbers</returns>
    /// <example>
    /// string phone = "(555) 123-4567";
    /// string cleaned = phone.GetNumericOnly(); // Returns "5551234567"
    /// </example>
    public static string GetNumericOnly(this string? value)
    {
        if (value.IsNullOrWhiteSpace())
            return string.Empty;

        return Regex.Replace(value, @"[^\d]", "");
    }

    /// <summary>
    /// Truncates a string to a maximum length and adds "..." if it was cut off.
    /// Useful for displaying long text in a limited space.
    /// </summary>
    /// <param name="value">The string to truncate</param>
    /// <param name="maxLength">Maximum number of characters to keep</param>
    /// <returns>The truncated string with "..." if applicable</returns>
    /// <example>
    /// string longText = "This is a very long description";
    /// string short = longText.Truncate(15); // Returns "This is a ve..."
    /// </example>
    public static string Truncate(this string? value, int maxLength)
    {
        if (value.IsNullOrWhiteSpace() || value.Length <= maxLength)
            return value ?? string.Empty;

        return value.Substring(0, maxLength) + "...";
    }
}
