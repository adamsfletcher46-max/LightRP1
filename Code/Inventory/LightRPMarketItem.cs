namespace LightRP;

public sealed class LightRPMarketItem
{
	public string ItemId { get; set; } = "";
	public string Name { get; set; } = "";
	public string Description { get; set; } = "";
	public int Price { get; set; }
	public int OutputAmount { get; set; }
	public int BreakEvenMinutes { get; set; }
	public string TemplateObjectName { get; set; } = "";
	public string Icon { get; set; } = "📦";
	public string RarityClass { get; set; } = "standard";
}
