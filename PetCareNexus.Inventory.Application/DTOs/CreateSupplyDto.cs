// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: DTO for creating a new Supply
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

namespace PetCareNexus.Inventory.Application.DTOs;

public class CreateSupplyDto
{
    public string SupplyName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public decimal UnitPrice { get; set; }
    public int QuantityInStock { get; set; }
    public int ReorderLevel { get; set; }
    public string? StorageLocation { get; set; }
}
