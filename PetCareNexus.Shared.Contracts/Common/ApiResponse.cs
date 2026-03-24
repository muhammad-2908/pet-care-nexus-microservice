// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Standard API response wrapper for all HTTP responses
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Shared.Contracts.Common;

/// <summary>
/// Standard wrapper for all API responses.
/// This ensures all our API endpoints return data in a consistent format,
/// making it easier for client applications to handle responses.
/// </summary>
/// <typeparam name="T">The type of data being returned</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates whether the operation was successful.
    /// True means everything went well, False means there was an error.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// A message describing the result.
    /// For example: "Pet created successfully" or "Email is required"
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The actual data being returned (if operation was successful).
    /// Could be a single object, a list, or null if there's no data to return.
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Collection of validation or error messages (if operation failed).
    /// Each error includes the field name and what went wrong.
    /// </summary>
    public List<string> Errors { get; set; } = new();

    /// <summary>
    /// Creates a successful response with data.
    /// Use this when an operation completes successfully and has data to return.
    /// </summary>
    /// <param name="data">The data to return</param>
    /// <param name="message">Optional success message</param>
    /// <returns>A successful API response</returns>
    /// <example>
    /// return ApiResponse&lt;Pet&gt;.SuccessResult(pet, "Pet retrieved successfully");
    /// </example>
    public static ApiResponse<T> SuccessResult(T data, string message = "Operation successful")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    /// <summary>
    /// Creates a failure response with error messages.
    /// Use this when an operation fails and you need to tell the user what went wrong.
    /// </summary>
    /// <param name="message">Main error message</param>
    /// <param name="errors">List of detailed error messages</param>
    /// <returns>A failure API response</returns>
    /// <example>
    /// return ApiResponse&lt;Pet&gt;.FailureResult(
    ///     "Validation failed",
    ///     new List&lt;string&gt; { "Email is required", "Name must be at least 2 characters" }
    /// );
    /// </example>
    public static ApiResponse<T> FailureResult(string message, List<string>? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Errors = errors ?? new List<string>()
        };
    }
}
