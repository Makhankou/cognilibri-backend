using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;
using LibraryApp.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly LibraryAppDbContext _db;

        public CategoryService(LibraryAppDbContext db)
        {
            _db = db;
        }

        public Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
        {
            return _db.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto(c.Id, c.Name))
                .ToListAsync(cancellationToken);
        }

        public async Task<ServiceResult<CategoryDto>> CreateAsync(
            CreateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();

            if (await NameExistsAsync(name, excludeId: null, cancellationToken))
            {
                return ServiceResult<CategoryDto>.Failure(DuplicateName(name));
            }

            var category = new Category { Name = name };
            _db.Categories.Add(category);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone else created the same name at the same moment,
                // and the unique index on Name blocked this insert.
                if (await NameExistsAsync(name, excludeId: null, cancellationToken))
                {
                    return ServiceResult<CategoryDto>.Failure(DuplicateName(name));
                }

                throw;
            }

            return ServiceResult<CategoryDto>.Success(new CategoryDto(category.Id, category.Name));
        }

        public async Task<ServiceResult<CategoryDto>> UpdateAsync(
            int id,
            UpdateCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var category = await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (category is null)
            {
                return ServiceResult<CategoryDto>.Failure(NotFound(id));
            }

            var name = request.Name.Trim();

            if (await NameExistsAsync(name, excludeId: id, cancellationToken))
            {
                return ServiceResult<CategoryDto>.Failure(DuplicateName(name));
            }

            category.Name = name;

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone else took this name at the same moment.
                if (await NameExistsAsync(name, excludeId: id, cancellationToken))
                {
                    return ServiceResult<CategoryDto>.Failure(DuplicateName(name));
                }

                throw;
            }

            return ServiceResult<CategoryDto>.Success(new CategoryDto(category.Id, category.Name));
        }

        public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var category = await _db.Categories
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (category is null)
            {
                return ServiceResult.Failure(NotFound(id));
            }

            var bookCount = await _db.Books
                .CountAsync(b => b.Categories.Any(c => c.Id == id), cancellationToken);

            if (bookCount > 0)
            {
                return ServiceResult.Failure(InUse(bookCount));
            }

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync(cancellationToken);

            return ServiceResult.Success();
        }

        private Task<bool> NameExistsAsync(string name, int? excludeId, CancellationToken cancellationToken)
        {
            var lowered = name.ToLowerInvariant();
            return _db.Categories.AnyAsync(
                c => c.Name.ToLower() == lowered && (excludeId == null || c.Id != excludeId),
                cancellationToken);
        }

        private static ServiceError NotFound(int id) => new(
            ServiceErrorType.NotFound,
            "Category not found",
            $"No category with id {id} exists.");

        private static ServiceError DuplicateName(string name) => new(
            ServiceErrorType.Conflict,
            "Category already exists",
            $"A category named '{name}' already exists.");

        private static ServiceError InUse(int bookCount) => new(
            ServiceErrorType.Conflict,
            "Category is in use",
            $"{bookCount} book(s) still use this category. Reassign or remove them before deleting it.");
    }
}
