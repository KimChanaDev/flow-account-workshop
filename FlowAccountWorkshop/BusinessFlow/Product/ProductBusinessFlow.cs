using System.Linq.Expressions;
using FlowAccountWorkshop.BusinessLogic.Validation;
using FlowAccountWorkshop.Models.Entities;
using FlowAccountWorkshop.Models.Request;
using FlowAccountWorkshop.Models.Response;
using FlowAccountWorkshop.Repositories;

namespace FlowAccountWorkshop.BusinessFlow.Product;

public class ProductBusinessFlow(IBaseRepository baseRepository)
{
    public ProductResponse CreateProduct(ProductRequest req)
    {
        return baseRepository.ExecuteInTransaction(() =>
        {
            CategoryEntity? availableCategory = baseRepository
                .GetByMasterContext<CategoryEntity>(c => !c.IsDeleted && c.Name == req.category)
                .FirstOrDefault();
            ProductEntity? existedProduct = baseRepository
                .GetByMasterContext<ProductEntity>(p => !p.IsDeleted && p.Sku == req.sku)
                .FirstOrDefault();
            ProductValidation.EnsureValidProductRequest(req, availableCategory, existedProduct);

            ProductEntity newProduct = baseRepository.Create(ProductEntity.Create(
                req.name, req.sku, req.price, req.stock, availableCategory!.Id));
            return ProductResponse.CreateFromProductEntity(newProduct);
        });
    }

    public List<ProductResponse> GetAllProducts(string? category)
    {
        Expression<Func<ProductEntity, bool>> predicate = category is null
            ? (p => !p.IsDeleted)
            : (p => !p.IsDeleted && p.Category.Name == category);
        IEnumerable<ProductEntity> products = baseRepository.GetByMasterContext(predicate, includeProperties: nameof(ProductEntity.Category));
        return products.Select(ProductResponse.CreateFromProductEntity).ToList();
    }

    public ProductResponse SellProduct(SellRequest req)
    {
        return baseRepository.ExecuteInTransaction(() =>
        {
            ProductEntity? product = baseRepository.GetByMasterContext<ProductEntity>(
                a => a.Id == req.productId, includeProperties: nameof(ProductEntity.Category))
                .FirstOrDefault();
            ProductValidation.EnsureProductCanSell(product, req.quantity);
            product!.Stock -= req.quantity;
            ProductEntity updatedProduct = baseRepository.Update(product);
            return ProductResponse.CreateFromProductEntity(updatedProduct);
        });
    }

    public List<ProductResponse> SearchProducts(string keyword)
    {
        string lowerKeyword = keyword.ToLower();
        IEnumerable<ProductEntity> products = baseRepository.GetByMasterContext<ProductEntity>(
            p => !p.IsDeleted && (p.Name.ToLower().Contains(lowerKeyword) || p.Sku.ToLower().Contains(lowerKeyword))
            , includeProperties: nameof(ProductEntity.Category));
        return products.Select(ProductResponse.CreateFromProductEntity).ToList();
    }

    public UpdatePriceResponse BulkPriceUpdate(UpdatePriceRequest[] req)
    {
        HashSet<int> allProductIds = req.Select(r => r.productId).ToHashSet();
        List<ProductEntity> foundProducts = baseRepository.GetByMasterContext<ProductEntity>(p => allProductIds.Contains(p.Id) && !p.IsDeleted).ToList();
        List<ProductEntity> toUpdate = foundProducts.Where(p =>
        {
            UpdatePriceRequest priceUpdate = req.First(r => r.productId == p.Id);
            if (priceUpdate.newPrice < 0)
            {
                return false;
            }
            p.Price = priceUpdate.newPrice;
            return true;
        }).ToList();
        baseRepository.UpdateAll(toUpdate);
        List<int> successProductId = toUpdate.Select(p => p.Id).ToList();
        return new UpdatePriceResponse()
        {
            failedCount = allProductIds.Count - toUpdate.Count,
            successCount = toUpdate.Count,
            failedProductIds = allProductIds.Except(successProductId).ToList(),
            successProductIds = successProductId
        };
    }
}