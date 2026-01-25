using System.Diagnostics.CodeAnalysis;
using FluentValidation;

namespace Shared.CustomValidator;

[ExcludeFromCodeCoverage]
public static class CustomeValidatorRules
{
    public static IRuleBuilderOptions<T, int> ProductStockRule<T>(this IRuleBuilder<T, int> ruleBuilder)
    {
        return ruleBuilder.GreaterThan(-1).WithMessage("จำนวนคงเหลือต้องไม่ติดลบ");
    }

    public static IRuleBuilderOptions<T, decimal> ProductPriceRule<T>(this IRuleBuilder<T, decimal> ruleBuilder)
    {
        return ruleBuilder.GreaterThan(0).WithMessage("ราคาต้องมากกว่า 0");
    }
    public static IRuleBuilderOptions<T, string> ProducNameRule<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.NotEmpty().WithMessage("ชื่อสินค้าต้องไม่ว่าง");
    }

    public static IRuleBuilderOptions<T, string> ProducCategoryRule<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.NotEmpty().WithMessage("ประเภทสินค้าไม่ตรงกับ ประเภทที่กำหนด");
    }

    public static IRuleBuilderOptions<T, string> ProductSkuRule<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(value => value == "อาหาร" || value == "เครื่องดื่ม" || value == "ของใช้" || value == "เสื้อผ้า").WithMessage("ประเภทสินค้าไม่ตรงกับ ประเภทที่กำหนด");
    }
}