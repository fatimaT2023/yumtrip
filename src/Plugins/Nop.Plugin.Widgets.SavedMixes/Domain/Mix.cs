using Nop.Core;

namespace Nop.Plugin.Widgets.SavedMixes.Domain;

/// <summary>A group of products that a customer named and saved</summary>
public class Mix : BaseEntity
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
}

public class MixItem : BaseEntity
{
    public int MixId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }

    /// <summary>Price of one when the mix was saved, in the primary store currency. Only used to tell the customer that it changed.</summary>
    public decimal SavedPrice { get; set; }
    public int DisplayOrder { get; set; }
}
