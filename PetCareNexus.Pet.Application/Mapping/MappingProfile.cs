// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: AutoMapper profile for Pet entity mappings
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using AutoMapper;
using PetCareNexus.Pet.Application.DTOs;
using PetCareNexus.Pet.Domain.Entities;

namespace PetCareNexus.Pet.Application.Mapping;

/// <summary>
/// AutoMapper configuration for mapping between Pet entities and DTOs.
/// This defines how to convert database entities to DTOs (for sending to clients)
/// and DTOs to entities (for saving to database).
/// Think of it as a translator between our internal objects and external data formats.
/// </summary>
public class MappingProfile : Profile
{
    /// <summary>
    /// Configures all mappings for Pet-related objects.
    /// </summary>
    public MappingProfile()
    {
        // ===== Pet Mappings =====

        // Mapping from Pet entity to PetDto (for reading data)
        CreateMap<Domain.Entities.Pet, PetDto>();

        // Mapping from CreatePetDto to Pet entity (for creating new pets)
        CreateMap<CreatePetDto, Domain.Entities.Pet>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)) // New pets are active by default
            .ForMember(dest => dest.Allergies, opt => opt.Ignore()) // Allergies added separately
            .ForMember(dest => dest.Vaccinations, opt => opt.Ignore()); // Vaccinations added separately

        // Mapping from UpdatePetDto to Pet entity (for updating existing pets)
        CreateMap<UpdatePetDto, Domain.Entities.Pet>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.OwnerId, opt => opt.Ignore()) // Don't change owner
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()) // Set by service if needed
            .ForMember(dest => dest.Allergies, opt => opt.Ignore()) // Don't update related collections
            .ForMember(dest => dest.Vaccinations, opt => opt.Ignore()); // Don't update related collections

        // ===== PetAllergy Mappings =====

        // Mapping from PetAllergy entity to PetAllergyDto (for reading data)
        CreateMap<PetAllergy, PetAllergyDto>();

        // Mapping from CreatePetAllergyDto to PetAllergy entity (for creating new allergies)
        CreateMap<CreatePetAllergyDto, PetAllergy>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Pet, opt => opt.Ignore()); // Navigation property handled by EF

        // Mapping from UpdatePetAllergyDto to PetAllergy entity (for updating existing allergies)
        CreateMap<UpdatePetAllergyDto, PetAllergy>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.PetId, opt => opt.Ignore()) // Don't change pet
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()) // Set by service if needed
            .ForMember(dest => dest.Pet, opt => opt.Ignore()); // Navigation property handled by EF

        // ===== Vaccination Mappings =====

        // Mapping from Vaccination entity to VaccinationDto (for reading data)
        CreateMap<Vaccination, VaccinationDto>();

        // Mapping from CreateVaccinationDto to Vaccination entity (for creating new vaccinations)
        CreateMap<CreateVaccinationDto, Vaccination>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // ID is auto-generated
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.Pet, opt => opt.Ignore()); // Navigation property handled by EF

        // Mapping from UpdateVaccinationDto to Vaccination entity (for updating existing vaccinations)
        CreateMap<UpdateVaccinationDto, Vaccination>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't change ID
            .ForMember(dest => dest.PetId, opt => opt.Ignore()) // Don't change pet
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Don't change creation date
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()) // Set by DbContext
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) // Don't change creator
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()) // Set by service if needed
            .ForMember(dest => dest.Pet, opt => opt.Ignore()); // Navigation property handled by EF
    }
}
