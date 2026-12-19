using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.SavedMixes.Models;

public enum MixItemState { Available, Limited, Out, Gone }

/// <summary>A product of a mix as it is in the store right now</summary>
public class MixItemModel
{
    public int ProductId { get; set; }
    public string Name { get; set; }
    public string Url { get; set; }
    public string Picture { get; set; }
    public int Quantity { get; set; }
    public MixItemState State { get; set; }
    public int Left { get; set; }
    public string Price { get; set; }

    /// <summary>The price when the mix was saved, when it is different now</summary>
    public string OldPrice { get; set; }

    /// <summary>In the primary store currency, for the quantity that can be bought</summary>
    public decimal Subtotal { get; set; }

    public int Buyable => State switch { MixItemState.Available => Quantity, MixItemState.Limited => Math.Min(Quantity, Left), _ => 0 };
}

public record MixModel : BaseNopModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<MixItemModel> Items { get; set; } = [];
    public string Total { get; set; }
    public bool IsGuest { get; set; }
    public string Notice { get; set; }
    public string Error { get; set; }
    public List<(int Id, string Name)> Regions { get; set; } = [];
    public PickerModel Picker { get; set; }
}

public record MixListModel : BaseNopModel
{
    public List<MixModel> Mixes { get; set; } = [];
    public int SavedId { get; set; }
    public string Notice { get; set; }
}

public class PickerModel
{
    public List<MixItemModel> Products { get; set; } = [];
    public int? NextPage { get; set; }
}
