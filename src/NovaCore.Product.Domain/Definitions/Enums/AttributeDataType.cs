namespace NovaCore.Product.Domain.Definitions.Enums;

public enum AttributeDataType : byte
{
    /// <summary>Free text.</summary>
    Text = 1,
    /// <summary>Whole number.</summary>
    Number = 2,
    /// <summary>Number with a fraction.</summary>
    Decimal = 3,
    /// <summary>Yes or no.</summary>
    Boolean = 4,
    /// <summary>Calendar date.</summary>
    Date = 5,
}
