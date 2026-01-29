using FlowAccountWorkshop.Models.Entities;
using FlowAccountWorkshop.Models.Request;
using System.ComponentModel.DataAnnotations;

namespace FlowAccountWorkshop.BusinessLogic.Validation;

public static class ProductValidation
{
    private const int SkuMinimum = 3;
    public static void EnsureValidProductRequest(
        ProductRequest req,
        CategoryEntity? availableCategory,
        ProductEntity? existedProduct)
    {
        List<string> errors = [];
        if (String.IsNullOrWhiteSpace(req.name))
            errors.Add("ชื่อสินค้าต้องไม่ว่าง");
        if (String.IsNullOrWhiteSpace(req.sku))
            errors.Add("รหัสสินค้าต้องไม่ว่าง");
        if (!String.IsNullOrWhiteSpace(req.sku) && req.sku.Length < SkuMinimum)
            errors.Add("รหัสสินค้าต้องมีอย่างน้อย 3 ตัวอักษร");
        if (req.price <= 0)
            errors.Add("ราคาต้องมากกว่า 0");
        if (req.stock < 0)
            errors.Add("จํานวนคงเหลือต้องมากกว่าหรือเท่ากับ 0");
        if (availableCategory == null)
            errors.Add("หมวดหมู่ไม่ถูกต้อง");
        if (existedProduct != null)
            errors.Add("รหัสสินค้าซ้ำ");

        if (errors.Count > 0)
            throw new CustomValidationException(errors);
    }

    public static void EnsureProductCanSell(ProductEntity? product, int quantity)
    {
        if (quantity <= 0)
            throw new ValidationException("กรุณาระบุ quantity มากกว่า 0");
        if (product == null)
            throw new ValidationException("ไม่พบสินค้า");
        if (product.Stock < quantity)
            throw new ValidationException("จํานวนคงเหลือของสินค้าไม่เพียงพอ");
    }
}
