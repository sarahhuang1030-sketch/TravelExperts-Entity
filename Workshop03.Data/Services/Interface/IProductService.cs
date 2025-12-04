namespace Workshop03.Data.Services.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDTO>> GetAllProducts();
        Task<ProductDTO> GetProductById(int productId);
        Task<ProductDTO> CreateProduct(ProductDTO product);
        Task<ProductDTO> UpdateProduct(int productId, ProductDTO product);
        Task<bool> DeleteProduct(int productId);

        Task<int> GetCount();

        //adding search function
        Task<IEnumerable<ProductDTO>> SearchProduct(string keyword);
    }
}
