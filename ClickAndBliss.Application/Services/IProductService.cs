using ClickAndBliss.Application.DTOs;

namespace ClickAndBliss.Application.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<IEnumerable<ProductDto>> GetPopularProductsAsync(int count);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
    Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
    Task<ProductDto> UpdateProductAsync(int id, CreateProductDto updateProductDto);
    Task DeleteProductAsync(int id);
    Task<double> GetProductRatingAsync(int productId);
}
