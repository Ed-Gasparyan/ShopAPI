using Domain.Models;
using ShopAPI.Application.DTOs.CategoryDTO;
using ShopAPI.Application.Services.Interfaces;
using ShopAPI.Application.Utilities;
using ShopAPI.Infrastructure.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ShopAPI.Application.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto)
        {
            try
            {
                var exists = await _categoryRepository.CategoryExistsByNameAsync(dto.Name);
                if (exists)
                {
                    throw new InvalidOperationException($"Category with name '{dto.Name}' already exists.");
                }

                var newCategory = new Category
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    CreatedDate = DateTime.UtcNow
                };
                await _categoryRepository.AddAsync(newCategory);

                return new CategoryDto
                {
                    Id = newCategory.Id,
                    Name = newCategory.Name,
                    Description = newCategory.Description,
                    CreatedDate = newCategory.CreatedDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, dto.Name);
                throw;
            }
        }

        public async Task DeleteCategoryAsync(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    throw new InvalidOperationException($"Category with ID {id} is not found.");
                }

                bool isUsed = await _categoryRepository.IsCategoryUsedAsync(id);
                if (isUsed)
                {
                    throw new InvalidOperationException("Cannot delete category because it is assigned to one or more products.");
                }

                await _categoryRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, id);
                throw;
            }
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    throw new ValidationException("Id must be greater than zero.");
                }

                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    throw new InvalidOperationException($"Category with ID {id} is not found.");
                }

                return new CategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    CreatedDate = category.CreatedDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, id);
                throw;
            }
        }

        public async Task<PaginatedList<CategoryDto>> GetCategoriesAsync(int pageNumber, int pageSize)
        {
            try
            {
                var totalCount = await _categoryRepository.CountAsync();
                var categories = await _categoryRepository.GetPagedAsync(pageNumber, pageSize);

                var categoryDtos = categories.Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    CreatedDate = c.CreatedDate,
                    UpdatedDate = c.UpdatedDate
                }).ToList();

                return new PaginatedList<CategoryDto>(categoryDtos, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, pageNumber, pageSize);
                throw;
            }
        }

        public async Task UpdateCategoryAsync(int id, CategoryUpdateDto dto)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    throw new InvalidOperationException($"Category with ID {id} is not found.");
                }

                bool exists = await _categoryRepository.CategoryExistsByNameExceptIdAsync(dto.Name, id);
                if (exists)
                {
                    throw new InvalidOperationException($"Category with name '{dto.Name}' already exists.");
                }

                category.Name = dto.Name;
                category.Description = dto.Description;
                category.UpdatedDate = DateTime.UtcNow;

                await _categoryRepository.UpdateAsync(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, id);
                throw;
            }
        }
    }
}
