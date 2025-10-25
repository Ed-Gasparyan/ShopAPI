using Domain.Models;
using ShopAPI.Application.DTOs.CategoryDTO;
using ShopAPI.Application.DTOs.ProductDTO;
using ShopAPI.Application.Services.Interfaces;
using ShopAPI.Application.Utilities;
using ShopAPI.Infrastructure.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ShopAPI.Application.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;

        public ProductService(ICategoryRepository categoryRepository, IProductRepository productRepository, ILogger<ProductService> logger)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<ProductDto> CreateProductAsync(ProductCreateDto dto)
        {
            try
            {
                var categories = await _categoryRepository.GetByIdsAsync(dto.CategoryIds);
                if (categories.Count != dto.CategoryIds.Count())
                {
                    throw new InvalidOperationException("Some categories are invalid.");
                }

                var product = new Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    Stock = dto.Stock,
                    CreatedDate = DateTime.UtcNow,
                    Categories = categories
                };

                await _productRepository.AddAsync(product);

                return new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Stock = product.Stock,
                    CreatedDate = product.CreatedDate,
                    Categories = categories.Select(c => new CategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Description = c.Description,
                        CreatedDate = c.CreatedDate,
                        UpdatedDate = c.UpdatedDate,
                    }).ToList(),
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, dto.Name);
                throw;
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdWithCategoriesAsync(id);
                if (product == null)
                {
                    throw new InvalidOperationException($"Product with ID {id} not found.");
                }

                await _productRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, id);
                throw;
            }
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdWithCategoriesAsync(id);
                if (product == null)
                {
                    throw new InvalidOperationException($"Product with ID {id} not found.");
                }

                return new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Stock = product.Stock,
                    CreatedDate = product.CreatedDate,
                    Categories = product.Categories.Select(x => new CategoryDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Description = x.Description,
                        CreatedDate = x.CreatedDate,
                        UpdatedDate = x.UpdatedDate
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, id);
                throw;
            }
        }

        public async Task<PaginatedList<ProductDto>> GetProductsAsync(int pageNumber, int pageSize)
        {
            try
            {
                var totalCount = await _productRepository.CountAsync();
                var products = await _productRepository.GetPagedWithCategoriesAsync(pageNumber, pageSize);

                var productDtos = products.Select(c => new ProductDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Price = c.Price,
                    Stock = c.Stock,
                    CreatedDate = c.CreatedDate,
                    Categories = c.Categories.Select(x => new CategoryDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Description = x.Description,
                        CreatedDate = x.CreatedDate,
                        UpdatedDate = x.UpdatedDate
                    }).ToList()
                }).ToList();

                return new PaginatedList<ProductDto>(productDtos, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, pageNumber, pageSize);
                throw;
            }
        }

        public async Task UpdateProductAsync(int id, ProductUpdateDto dto)
        {
            try
            {
                var product = await _productRepository.GetByIdWithCategoriesAsync(id);
                if (product == null)
                {
                    throw new InvalidOperationException($"Product with ID {id} not found.");
                }

                product.Name = dto.Name;
                product.Price = dto.Price;
                product.Stock = dto.Stock;
                product.UpdatedDate = DateTime.UtcNow;

                var categories = await _categoryRepository.GetByIdsAsync(dto.CategoryIds);
                if (categories.Count != dto.CategoryIds.Count)
                {
                    throw new InvalidOperationException("Some categories are invalid.");
                }

                product.Categories.Clear();
                foreach (var category in categories)
                {
                    product.Categories.Add(category);
                }

                await _productRepository.UpdateAsync(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message, id);
                throw;
            }
        }
    }
}
