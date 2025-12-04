using Microsoft.VisualBasic.FileIO;

namespace Workshop03.Data.Services
{
    /// <summary>
    /// Service class for managing product operations including CRUD operations.
    /// </summary>
    public class ProductService : IProductService
    {
        /// <summary>
        /// Creates a new product in the database.
        /// </summary>
        /// <param name="product">The product data transfer object containing the product information.</param>
        /// <returns>The created product with the assigned ProductId.</returns>
        public Task<ProductDTO> CreateProduct(ProductDTO product)
        {
            using var context = new TravelExpertsContext();

            if (context.Products.Any(p => p.ProdName == product.ProdName))
            {
                throw new DbUpdateException($"Product with Name {product.ProdName} already exists.");
            }

            var newProduct = new Product
            {
                ProdName = product.ProdName,
                ProductId = product.ProductId
            };

            context.Products.Add(newProduct);
            context.SaveChanges();

            return Task.FromResult(new ProductDTO
            {
                ProductId = newProduct.ProductId,
                ProdName = newProduct.ProdName
            });
        }

        /// <summary>
        /// Retrieves all products from the database.
        /// </summary>
        /// <returns>A collection of all products.</returns>
        public Task<IEnumerable<ProductDTO>> GetAllProducts()
        {
            using var context = new TravelExpertsContext();

            var products = context.Products.Select(p => new ProductDTO
            {
                ProductId = p.ProductId,
                ProdName = p.ProdName
            }).ToList();

            return Task.FromResult<IEnumerable<ProductDTO>>(products);
        }

        /// <summary>
        /// Retrieves a specific product by its ID.
        /// </summary>
        /// <param name="productId">The unique identifier of the product.</param>
        /// <returns>The product if found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the product is not found.</exception>
        public Task<ProductDTO> GetProductById(int productId)
        {
            using var context = new TravelExpertsContext();

            var product = context.Products
                .Where(p => p.ProductId == productId)
                .Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    ProdName = p.ProdName
                })
                .FirstOrDefault() ?? throw new InvalidOperationException($"Product with ID {productId} not found.");

            return Task.FromResult(product);
        }

        /// <summary>
        /// Updates an existing product with new information.
        /// </summary>
        /// <param name="productId">The unique identifier of the product to update.</param>
        /// <param name="product">The product data transfer object containing the updated information.</param>
        /// <returns>The updated product.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the product is not found.</exception>
        /// <remarks>
        /// Only non-null properties in the product parameter will be updated. Existing values are preserved for null properties.
        /// </remarks>
        public Task<ProductDTO> UpdateProduct(int productId, ProductDTO product)
        {
            using var context = new TravelExpertsContext();

            if (context.Products.Any(p => p.ProdName == product.ProdName && p.ProductId != productId))
            {
                throw new DbUpdateException($"Product with Name {product.ProdName} already exists.");
            }

            var existingProduct = context.Products.Find(productId) ?? throw new InvalidOperationException($"Product with ID {productId} not found.");

            existingProduct.ProdName = product.ProdName ?? existingProduct.ProdName;
            context.SaveChanges();

            return Task.FromResult(new ProductDTO
            {
                ProductId = existingProduct.ProductId,
                ProdName = existingProduct.ProdName
            });
        }

        /// <summary>
        /// Deletes a product from the database by its ID.
        /// </summary>
        /// <param name="productId">The unique identifier of the product to delete.</param>
        /// <returns>True if the product was successfully deleted; otherwise, false.</returns>
        public Task<bool> DeleteProduct(int productId)
        {
            using var context = new TravelExpertsContext();

            var product = context.Products.Find(productId);

            if (product == null)
            {
                return Task.FromResult(false);
            }

            context.Products.Remove(product);
            context.SaveChanges();

            return Task.FromResult(true);
        }

        public Task<int> GetCount()
        {
            using var context = new TravelExpertsContext();
            int count = context.Products.Count();
            return Task.FromResult(count);
        }

        public Task<IEnumerable<ProductDTO>> SearchProduct(string keyword)
        {
            using var context = new TravelExpertsContext();

            var results = context.Products
                .Where(p => p.ProdName.Contains(keyword))   // simple search
                .Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    ProdName = p.ProdName,
                })
                .ToList();

            return Task.FromResult<IEnumerable<ProductDTO>>(results);
        }

       

    }
}
