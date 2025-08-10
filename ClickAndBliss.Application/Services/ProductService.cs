using ClickAndBliss.Application.DTOs;
using ClickAndBliss.Domain.Interfaces;
using ClickAndBliss.Domain.Entities;

namespace ClickAndBliss.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return null;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                StockQuantity = product.StockQuantity,
                Category = product.Category,
                Brand = product.Brand,
                AverageRating = product.AverageRating,
                ReviewCount = product.ReviewCount,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt
            };
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                StockQuantity = p.StockQuantity,
                Category = p.Category,
                Brand = p.Brand,
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            });
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
        {
            var products = await _productRepository.GetByCategoryAsync(category);
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                StockQuantity = p.StockQuantity,
                Category = p.Category,
                Brand = p.Brand,
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            });
        }

        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
        {
            var products = await _productRepository.SearchAsync(searchTerm);
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                StockQuantity = p.StockQuantity,
                Category = p.Category,
                Brand = p.Brand,
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            });
        }

        public async Task<IEnumerable<ProductDto>> GetPopularProductsAsync(int count)
        {
            var products = await _productRepository.GetPopularProductsAsync(count);
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                StockQuantity = p.StockQuantity,
                Category = p.Category,
                Brand = p.Brand,
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            });
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createDto)
        {
            var product = new Product
            {
                Name = createDto.Name,
                Description = createDto.Description,
                Price = createDto.Price,
                ImageUrl = createDto.ImageUrl,
                StockQuantity = createDto.StockQuantity,
                Category = createDto.Category,
                Brand = createDto.Brand,
                AverageRating = 0,
                ReviewCount = 0,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdProduct = await _productRepository.CreateAsync(product);

            return new ProductDto
            {
                Id = createdProduct.Id,
                Name = createdProduct.Name,
                Description = createdProduct.Description,
                Price = createdProduct.Price,
                ImageUrl = createdProduct.ImageUrl,
                StockQuantity = createdProduct.StockQuantity,
                Category = createdProduct.Category,
                Brand = createdProduct.Brand,
                AverageRating = createdProduct.AverageRating,
                ReviewCount = createdProduct.ReviewCount,
                IsActive = createdProduct.IsActive,
                CreatedAt = createdProduct.CreatedAt
            };
        }

        public async Task<ProductDto> UpdateProductAsync(int id, CreateProductDto updateDto)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                throw new InvalidOperationException("Продукт не найден");
            }

            existingProduct.Name = updateDto.Name;
            existingProduct.Description = updateDto.Description;
            existingProduct.Price = updateDto.Price;
            existingProduct.ImageUrl = updateDto.ImageUrl;
            existingProduct.StockQuantity = updateDto.StockQuantity;
            existingProduct.Category = updateDto.Category;
            existingProduct.Brand = updateDto.Brand;

            var updatedProduct = await _productRepository.UpdateAsync(existingProduct);

            return new ProductDto
            {
                Id = updatedProduct.Id,
                Name = updatedProduct.Name,
                Description = updatedProduct.Description,
                Price = updatedProduct.Price,
                ImageUrl = updatedProduct.ImageUrl,
                StockQuantity = updatedProduct.StockQuantity,
                Category = updatedProduct.Category,
                Brand = updatedProduct.Brand,
                AverageRating = updatedProduct.AverageRating,
                ReviewCount = updatedProduct.ReviewCount,
                IsActive = updatedProduct.IsActive,
                CreatedAt = updatedProduct.CreatedAt
            };
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                throw new InvalidOperationException("Продукт не найден");
            }

            await _productRepository.DeleteAsync(id);
        }

        public async Task<double> GetProductRatingAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
            {
                throw new InvalidOperationException("Продукт не найден");
            }

            return product.AverageRating;
        }
    }
}
