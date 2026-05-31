using Sandbox;
using Sandbox.Npcs;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace LightRP;

public static class LightRPInventorySystem
{
	public static readonly List<LightRPMarketItem> MarketItems = new()
	{
		new()
		{
			ItemId = "money_printer_standard",
			Name = "Standard Money Printer",
			Description = "$10 every 30 seconds",
			Price = 300,
			OutputAmount = 10,
			BreakEvenMinutes = 15,
			TemplateObjectName = "MoneyPrinter_1",
			Icon = "🖨️",
			RarityClass = "standard"
		},

		new()
		{
			ItemId = "money_printer_gold",
			Name = "Gold Money Printer",
			Description = "$25 every 30 seconds",
			Price = 1000,
			OutputAmount = 25,
			BreakEvenMinutes = 20,
			TemplateObjectName = "MoneyPrinter_2",
			Icon = "🟨",
			RarityClass = "gold"
		},

		new()
		{
			ItemId = "money_printer_diamond",
			Name = "Diamond Money Printer",
			Description = "$75 every 30 seconds",
			Price = 4500,
			OutputAmount = 75,
			BreakEvenMinutes = 30,
			TemplateObjectName = "MoneyPrinter_3",
			Icon = "💎",
			RarityClass = "diamond"
		},

		new()
		{
			ItemId = "money_printer_void",
			Name = "Void Money Printer",
			Description = "$250 every 30 seconds",
			Price = 25000,
			OutputAmount = 250,
			BreakEvenMinutes = 50,
			TemplateObjectName = "MoneyPrinter_4",
			Icon = "🌌",
			RarityClass = "void"
		},

		new()
		{
			ItemId = "weed_seed",
			Name = "Weed Seed",
			Description = "Plant this in a plant pot to start growing weed.",
			Price = 250,
			OutputAmount = 0,
			BreakEvenMinutes = 0,
			TemplateObjectName = "LightRP_Weed_Seed",
			Icon = "🌱",
			RarityClass = "standard"
		},

		new()
		{
			ItemId = "plant_pot",
			Name = "Plant Pot",
			Description = "Placeable pot used to grow weed plants.",
			Price = 750,
			OutputAmount = 0,
			BreakEvenMinutes = 0,
			TemplateObjectName = "LightRP_Plant_Pot",
			Icon = "🪴",
			RarityClass = "standard"
		},

		new()
		{
			ItemId = "drying_rack",
			Name = "Drying Rack",
			Description = "Dries wet weed into dried weed.",
			Price = 2500,
			OutputAmount = 0,
			BreakEvenMinutes = 0,
			TemplateObjectName = "LightRP_Drying_Rack",
			Icon = "🧺",
			RarityClass = "gold"
		}
	};

	public static LightRPMarketItem FindItem( string itemId )
	{
		var item = MarketItems.FirstOrDefault( x => x.ItemId == itemId );

		if ( item != null )
			return item;

		if ( itemId == "weed_wet" )
		{
			return new LightRPMarketItem
			{
				ItemId = "weed_wet",
				Name = "Wet Weed",
				Description = "Freshly harvested weed. Dry it on a drying rack.",
				Price = 0,
				OutputAmount = 0,
				BreakEvenMinutes = 0,
				TemplateObjectName = "LightRP_Wet_Weed",
				Icon = "🌿",
				RarityClass = "standard"
			};
		}

		if ( itemId == "weed_dried" )
		{
			return new LightRPMarketItem
			{
				ItemId = "weed_dried",
				Name = "Dried Weed",
				Description = "Dried weed ready to sell or package later.",
				Price = 0,
				OutputAmount = 0,
				BreakEvenMinutes = 0,
				TemplateObjectName = "LightRP_Dried_Weed",
				Icon = "🍃",
				RarityClass = "gold"
			};
		}

		if ( itemId == "youtube_tv" )
		{
			return new LightRPMarketItem
			{
				ItemId = "youtube_tv",
				Name = "YouTube TV",
				Description = "Spawn a TV that can play YouTube videos using the TV Remote tool.",
				Price = 1500,
				OutputAmount = 0,
				BreakEvenMinutes = 0,
				TemplateObjectName = "LightRP_YouTube_TV",
				Icon = "📺",
				RarityClass = "standard"
			};
		}

		return null;
	}

	public static List<string> GetInventoryItemIds( LightRPData data )
	{
		if ( data == null || string.IsNullOrWhiteSpace( data.InventoryJson ) )
			return new();

		try
		{
			return JsonSerializer.Deserialize<List<string>>( data.InventoryJson ) ?? new();
		}
		catch
		{
			return new();
		}
	}

	public static void SetInventoryItemIds( LightRPData data, List<string> itemIds )
	{
		if ( data == null )
			return;

		data.InventoryJson = JsonSerializer.Serialize( itemIds ?? new() );
	}

	public static bool AddInventoryItem( LightRPData data, string itemId )
	{
		if ( data == null )
			return false;

		if ( FindItem( itemId ) == null )
			return false;

		var items = GetInventoryItemIds( data );
		items.Add( itemId );

		SetInventoryItemIds( data, items );

		return true;
	}

	public static bool RemoveInventoryItem( LightRPData data, string itemId )
	{
		if ( data == null )
			return false;

		var items = GetInventoryItemIds( data );

		if ( !items.Remove( itemId ) )
			return false;

		SetInventoryItemIds( data, items );

		return true;
	}

	public static bool SpawnItemFromInventory( LightRPData data, string itemId )
	{
		if ( data == null || !data.GameObject.IsValid() )
			return false;

		var item = FindItem( itemId );

		if ( item == null )
			return false;

		var player = Game.ActiveScene.GetAllComponents<Player>()
			.FirstOrDefault( x => x.SteamId.ToString() == data.SteamId );

		Vector3 eyePosition;
		Rotation eyeRotation;

		if ( player != null )
		{
			eyePosition = player.EyeTransform.Position;
			eyeRotation = player.EyeTransform.Rotation;
		}
		else
		{
			eyePosition = data.GameObject.WorldPosition + Vector3.Up * 64f;
			eyeRotation = data.GameObject.WorldRotation;
		}

		if ( item.ItemId == "plant_pot" )
		{
			var pot = LightRPPlantPot.SpawnPlantPot(
				eyePosition,
				eyeRotation,
				data.SteamId
			);

			if ( !pot.IsValid() )
			{
				Log.Warning( "[LightRP Inventory] Failed to spawn plant pot." );
				return false;
			}

			Log.Info( $"[LightRP Inventory] Spawned Plant Pot for {data.PlayerName}." );
			return true;
		}

		if ( item.ItemId == "drying_rack" )
		{
			var rack = LightRPDryingRack.SpawnDryingRack(
				eyePosition,
				eyeRotation,
				data.SteamId
			);

			if ( !rack.IsValid() )
			{
				Log.Warning( "[LightRP Inventory] Failed to spawn drying rack." );
				return false;
			}

			Log.Info( $"[LightRP Inventory] Spawned Drying Rack for {data.PlayerName}." );
			return true;
		}

		if ( item.ItemId == "weed_wet" || item.ItemId == "weed_dried" )
		{
			var harvest = LightRPWeedHarvest.SpawnWeedHarvest(
				eyePosition,
				eyeRotation,
				item.ItemId == "weed_dried"
			);

			if ( !harvest.IsValid() )
			{
				Log.Warning( $"[LightRP Inventory] Failed to spawn {item.Name}." );
				return false;
			}

			Log.Info( $"[LightRP Inventory] Spawned {item.Name} for {data.PlayerName}." );
			return true;
		}

		var printer = LightRPMoneyPrinter.SpawnPrinter(
			item.TemplateObjectName,
			eyePosition,
			eyeRotation
		);

		if ( printer == null )
		{
			Log.Warning( $"[LightRP Inventory] Failed to spawn printer template: {item.TemplateObjectName}" );
			return false;
		}

		Log.Info( $"[LightRP Inventory] Spawned {item.Name} for {data.PlayerName}." );

		return true;
	}
}

public static class LightRPInventoryRpc
{
	[Rpc.Host]
	public static void RequestBuyItem( string steamId, string itemId )
	{
		if ( string.IsNullOrWhiteSpace( steamId ) )
			return;

		var data = FindData( steamId );

		if ( data == null )
			return;

		var item = LightRPInventorySystem.FindItem( itemId );

		if ( item == null )
			return;

		if ( data.Money < item.Price )
		{
			Log.Info( $"[LightRP Inventory] {data.PlayerName} tried to buy {item.Name} but could not afford it." );
			return;
		}

		data.Money -= item.Price;

		if ( !LightRPInventorySystem.AddInventoryItem( data, item.ItemId ) )
			return;

		_ = WebAPI.SavePlayer( data );
		_ = WebAPI.SaveInventory( data );

		Log.Info( $"[LightRP Inventory] {data.PlayerName} bought {item.Name} for ${item.Price:N0}." );
	}

	[Rpc.Host]
	public static void RequestUseItem( string steamId, string itemId )
	{
		if ( string.IsNullOrWhiteSpace( steamId ) )
			return;

		var data = FindData( steamId );

		if ( data == null )
			return;

		if ( !LightRPInventorySystem.GetInventoryItemIds( data ).Contains( itemId ) )
			return;

		if ( !LightRPInventorySystem.SpawnItemFromInventory( data, itemId ) )
			return;

		if ( !LightRPInventorySystem.RemoveInventoryItem( data, itemId ) )
			return;

		_ = WebAPI.SaveInventory( data );
	}

	static LightRPData FindData( string steamId )
	{
		return Game.ActiveScene.GetAllComponents<LightRPData>()
			.FirstOrDefault( x => x.IsRealPlayer && x.SteamId == steamId );
	}
}
