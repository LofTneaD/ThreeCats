using Microsoft.EntityFrameworkCore;
using ThreeCats.Application.DTOs.Pets;
using ThreeCats.Application.Interfaces.Pets;
using ThreeCats.Domain.Entities;
using ThreeCats.Infrastructure.Data;
using ThreeCats.Application.Models.Pagination;
using ThreeCats.Application.Validation;

namespace ThreeCats.Infrastructure.Services;

public class PetManagementService : IPetManagementService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public PetManagementService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<PagedResult<PetDto>> GetAllAsync(
    PagedRequest request,
    CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.Pets
            .AsNoTracking()
            .OrderBy(pet => pet.Name)
            .ThenBy(pet => pet.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(request.Skip)
            .Take(request.NormalizedPageSize)
            .Select(pet => new PetDto(
                pet.Id,
                pet.ClientId,
                pet.Name,
                pet.Species,
                pet.Breed,
                pet.Sex,
                pet.BirthDate,
                pet.Weight,
                pet.Notes))
            .ToListAsync(cancellationToken);

        return new PagedResult<PetDto>(
            items,
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            totalCount);
    }

    public async Task<IReadOnlyList<PetDto>> GetAllForSelectionAsync(
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Pets
            .AsNoTracking()
            .OrderBy(pet => pet.Name)
            .ThenBy(pet => pet.Id)
            .Select(pet => new PetDto(
                pet.Id,
                pet.ClientId,
                pet.Name,
                pet.Species,
                pet.Breed,
                pet.Sex,
                pet.BirthDate,
                pet.Weight,
                pet.Notes))
            .ToListAsync(cancellationToken);
    }

    public async Task<PetDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Pets
            .AsNoTracking()
            .Where(pet => pet.Id == id)
            .Select(pet => new PetDto(
                pet.Id,
                pet.ClientId,
                pet.Name,
                pet.Species,
                pet.Breed,
                pet.Sex,
                pet.BirthDate,
                pet.Weight,
                pet.Notes))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid> CreateAsync(
        CreatePetDto dto,
        CancellationToken cancellationToken = default)
    {
        DataAnnotationsValidator.Validate(dto);

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var pet = new Pet
        {
            Id = Guid.NewGuid(),
            ClientId = dto.ClientId,
            Name = dto.Name,
            Species = dto.Species,
            Breed = dto.Breed,
            Sex = dto.Sex,
            BirthDate = dto.BirthDate,
            Weight = dto.Weight,
            Notes = dto.Notes
        };

        context.Pets.Add(pet);

        await context.SaveChangesAsync(cancellationToken);

        return pet.Id;
    }

    public async Task<bool> UpdateAsync(
        UpdatePetDto dto,
        CancellationToken cancellationToken = default)
    {
        DataAnnotationsValidator.Validate(dto);

        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var pet = await context.Pets
            .FirstOrDefaultAsync(
                pet => pet.Id == dto.Id,
                cancellationToken);

        if (pet is null)
            return false;

        pet.Name = dto.Name;
        pet.Species = dto.Species;
        pet.Breed = dto.Breed;
        pet.Sex = dto.Sex;
        pet.BirthDate = dto.BirthDate;
        pet.Weight = dto.Weight;
        pet.Notes = dto.Notes;

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var pet = await context.Pets
            .FirstOrDefaultAsync(
                pet => pet.Id == id,
                cancellationToken);

        if (pet is null)
            return false;

        context.Pets.Remove(pet);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<IReadOnlyList<PetDto>> SearchForSelectionAsync(
        string? searchTerm,
        int limit = 20,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.Pets.AsNoTracking();
        var normalizedSearch = searchTerm?.Trim();

        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            query = query.Where(pet =>
                pet.Name.Contains(normalizedSearch) ||
                pet.Species.Contains(normalizedSearch) ||
                pet.Breed.Contains(normalizedSearch));
        }

        return await query
            .OrderBy(pet => pet.Name)
            .ThenBy(pet => pet.Id)
            .Take(Math.Clamp(limit, 1, 50))
            .Select(pet => new PetDto(
                pet.Id,
                pet.ClientId,
                pet.Name,
                pet.Species,
                pet.Breed,
                pet.Sex,
                pet.BirthDate,
                pet.Weight,
                pet.Notes))
            .ToListAsync(cancellationToken);
    }
}
