// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for updating a Role
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Identity.Application.DTOs;

/// <summary>
/// Data Transfer Object for updating an existing Role.
/// </summary>
public class UpdateRoleDto
{
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
