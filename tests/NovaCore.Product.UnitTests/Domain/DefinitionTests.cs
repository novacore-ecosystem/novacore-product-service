using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Product.Domain.Catalog;
using NovaCore.Product.Domain.Definitions;
using NovaCore.Product.Domain.Definitions.Enums;
using NovaCore.Product.Domain.Catalog.ValueObjects;
using NovaCore.Product.Domain.Common;
using NovaCore.Product.Domain.Definitions.ValueObjects;
using NovaCore.Product.Domain.Products.ValueObjects;

namespace NovaCore.Product.UnitTests.Domain;

public class DefinitionTests
{
    [Theory]
    [InlineData(AttributeDataType.Number, "12", true)]
    [InlineData(AttributeDataType.Number, "1.5", false)]
    [InlineData(AttributeDataType.Decimal, "1.5", true)]
    [InlineData(AttributeDataType.Boolean, "yes", false)]
    [InlineData(AttributeDataType.Date, "2026-12-14", true)]
    [InlineData(AttributeDataType.Text, "", false)]
    public void A_specification_accepts_values_of_its_type(
        AttributeDataType dataType,
        string value,
        bool accepted)
    {
        var definition = SpecificationDefinition.Create(
            Guid.CreateVersion7(),
            Code.Create("size"),
            dataType,
            "Size");

        definition.Accepts(value).ShouldBe(accepted);
    }

    [Fact]
    public void Value_codes_are_unique_in_a_choice()
    {
        var definition = OptionDefinition.Create(Code.Create("color"), "Color");
        definition.AddValue(
            Code.Create("red"),
            "Red",
            sortOrder: 1);

        Should.Throw<BusinessRuleException>(() => definition.AddValue(
            Code.Create("RED"),
            "Red",
            sortOrder: 2));
    }

    [Fact]
    public void Translations_are_limited_to_supported_languages()
    {
        var category = Category.Create(CatalogSlug.Create("hair"), "Hair");
        var translations = new Dictionary<string, Translation>
        {
            ["xx"] = new("Tóc"),
        };

        Should.Throw<InvalidArgumentException>(() => category.Translate(translations));
    }
}
