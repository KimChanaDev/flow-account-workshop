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
    }
}