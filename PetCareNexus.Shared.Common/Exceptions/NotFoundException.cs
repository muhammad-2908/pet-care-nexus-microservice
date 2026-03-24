// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Custom exception thrown when a requested resource is not found
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Shared.Common.Exceptions;

/// <summary>
/// Exception thrown when trying to access a resource that doesn't exist.
/// For example, when trying to find a pet with an ID that's not in the database.
/// This helps the application handle "not found" scenarios in a consistent way.
/// </summary>
public class NotFoundException : Exception
{
    /// <summary>
    /// Creates a new NotFoundException with a simple message.
    /// </summary>
    /// <param name="message">Description of what was not found</param>
    /// <example>
    /// throw new NotFoundException("Pet with ID 123 was not found");
    /// </example>
    public NotFoundException(string message) : base(message)
    {
    }

    /// <summary>
    /// Creates a new NotFoundException with details about what type of thing was not found.
    /// </summary>
    /// <param name="name">The type of resource (e.g., "Pet", "Owner", "Appointment")</param>
    /// <param name="key">The identifier that was searched for</param>
    /// <example>
    /// throw new NotFoundException("Pet", petId);
    /// // This creates a message like: "Pet with key '123' was not found"
    /// </example>
    public NotFoundException(string name, object key)
        : base($"{name} with key '{key}' was not found")
    {
    }
}
