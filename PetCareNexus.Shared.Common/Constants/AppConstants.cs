// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Application-wide constant values used across all services
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Shared.Common.Constants;

/// <summary>
/// Contains constant values used throughout the entire application.
/// These are fixed values that don't change and are referenced by multiple parts of the system.
/// </summary>
public static class AppConstants
{
    /// <summary>
    /// JWT (JSON Web Token) related constants.
    /// These are used for user authentication and security.
    /// </summary>
    public static class Jwt
    {
        /// <summary>
        /// The secret key used to sign JWT tokens.
        /// In production, this should be stored securely in configuration, not here!
        /// </summary>
        public const string SecretKey = "PetCareNexus_SuperSecretKey_ChangeInProduction_2025";

        /// <summary>
        /// Who issued the token (our application name).
        /// </summary>
        public const string Issuer = "PetCareNexus";

        /// <summary>
        /// Who the token is intended for (our application's users).
        /// </summary>
        public const string Audience = "PetCareNexusUsers";

        /// <summary>
        /// How long a token remains valid (in minutes).
        /// After 60 minutes, users will need to log in again.
        /// </summary>
        public const int ExpiryMinutes = 60;
    }

    /// <summary>
    /// User role names used for access control.
    /// Different users have different permissions based on their role.
    /// </summary>
    public static class Roles
    {
        /// <summary>
        /// System administrator - has full access to everything.
        /// </summary>
        public const string Admin = "Admin";

        /// <summary>
        /// Veterinarian - can view and manage medical records, appointments, etc.
        /// </summary>
        public const string Veterinarian = "Veterinarian";

        /// <summary>
        /// Receptionist - can manage appointments, register patients, process payments.
        /// </summary>
        public const string Receptionist = "Receptionist";

        /// <summary>
        /// Pet owner - can view their pet's records, book appointments.
        /// </summary>
        public const string PetOwner = "PetOwner";
    }

    /// <summary>
    /// Database configuration constants.
    /// </summary>
    public static class Database
    {
        /// <summary>
        /// Maximum number of characters allowed for email addresses.
        /// </summary>
        public const int EmailMaxLength = 256;

        /// <summary>
        /// Maximum number of characters for person names.
        /// </summary>
        public const int NameMaxLength = 100;

        /// <summary>
        /// Maximum number of characters for phone numbers.
        /// </summary>
        public const int PhoneMaxLength = 20;

        /// <summary>
        /// Maximum number of characters for street addresses.
        /// </summary>
        public const int AddressMaxLength = 500;
    }

    /// <summary>
    /// API-related constants.
    /// </summary>
    public static class Api
    {
        /// <summary>
        /// Current version of the API.
        /// Used in the API URL (e.g., /api/v1/users).
        /// </summary>
        public const string Version = "v1";

        /// <summary>
        /// Default number of records to return per page when listing data.
        /// </summary>
        public const int DefaultPageSize = 20;

        /// <summary>
        /// Maximum number of records allowed per page.
        /// Prevents users from requesting too much data at once.
        /// </summary>
        public const int MaxPageSize = 100;
    }
}
