// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: AutoMapper profile for PetOwner entity mappings
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.PetOwner.Application.DTOs;

namespace PetCareNexus.PetOwner.Application.Mapping;

/// <summary>
/// AutoMapper configuration for mapping between PetOwner entities and DTOs.
/// This defines how to convert database entities to DTOs (for sending to clients)
/// and DTOs to entities (for saving to database).
/// Think of it as a translator between our internal objects and external data formats.
/// </summary>
public class MappingProfile : Profile
{
    /// <summary>
    /// Configures all mappings for PetOwner-related objects.
    /// </summary>
    public MappingProfile()
    {
        // Mapping from PetOwner entity to PetOwnerDto (for reading data)
        // AutoMapper automatically maps properties with matching names
        CreateMap<Domain.Entities.PetOwner, PetOwnerDto>();

        // Mapping from CreatePetOwnerDto to PetOwner entity (for creating new owners)
        CreateMap<CreatePetOwnerDto, Domain.Entities.PetOwner>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)); // New owners are active by default

        // Mapping from UpdatePetOwnerDto to PetOwner entity (for updating existing owners)
        CreateMap<UpdatePetOwnerDto, Domain.Entities.PetOwner>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.Email, opt => opt.Ignore()) // Don't change email
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()); // Set by service if needed
    }
}
