using SPTarkov.Common.Logger;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using System.Reflection;
using System.Text.Json;

namespace SpecialSlots_Server;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.jbs4bmx.specialslots";
    public string Name { get; init; } = "SpecialSlots";
    public string Author { get; init; } = "jbs4bmx";
    public List<string>? Contributors { get; init; } = null;
    public SemanticVersioning.Version Version { get; init; } = new("5.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public List<string>? Incompatibilities { get; init; } = null;
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } = null;
    public string? Url { get; init; } = null;
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;
}

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class SpecialSlotsServer(SptLogger<SpecialSlotsServer> logger, TemplateTable templateTable) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        // Load mod config (supports .jsonc comments)
        var pathToMod = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        var config = System.IO.Path.Combine(pathToMod, "config.jsonc");

        ModConfig? ssConfig = null;
        if (File.Exists(config))
        {
            try
            {
                // Parse with comment handling and deserialize
                var raw = File.ReadAllText(config);
                raw = System.Text.RegularExpressions.Regex.Replace(raw, @"/\*.*?\*/", string.Empty, System.Text.RegularExpressions.RegexOptions.Singleline);
                raw = System.Text.RegularExpressions.Regex.Replace(raw, @"//.*?$", string.Empty, System.Text.RegularExpressions.RegexOptions.Multiline);
                var opts = new JsonSerializerOptions { AllowTrailingCommas = true };
                ssConfig = JsonSerializer.Deserialize<ModConfig>(raw, opts);
            }
            catch (Exception ex)
            {
                logger.Warning($"[SS] Failed to parse config.jsonc: {ex.Message}");
            }
        }

        if (ssConfig == null)
        {
            logger.Warning("[SS] No config found or failed to parse 'config.jsonc'. Aborting SpecialSlots OnLoad.");
            return Task.CompletedTask;
        }

        var items = templateTable.Items;
        const string svmId = "a8edfb0bce53d103d3f62b9b";

        List<MongoId> IdList = [];

        // (Slot) Default Inventory >> Pockets: 55d72a274bdc2de3098b456c (Filters to 557596e64bdc2dc2118b4571)
        // (Item) Pockets Large (5@ 1hx2v): 5af99e9186f7747c447120b8
        // (Item) Pockets 1x4 (4@ 1hx1v): 557ffd194bdc2d28148b457f
        // (Item) Pockets 2x3 (1@ 1hx3v + 3@ 2hx3v + 1@ 1hx3v): 64cbd95a29b9b4283e216ff5
        // (Item) Pockets 1x3 (5@ 1hx3v): 60c7272c204bc17802313365
        // (Item) Pockets 1x4 TUE (1@ 1hx1v + 2@ 1hx2v + 1@ 1hx1v)(Slots x 3): 65e080be269cbd5c5005e529
        // (Item) Pockets 1x4 with special slots (4@ 1hx1v) (Slots x 3) (Default): 627a4e6b255f7527fb05a0f6
        // (Node) Pockets: 557596e64bdc2dc2118b4571

        items.TryGetValue(new MongoId("627a4e6b255f7527fb05a0f6"), out var defaultPockets);
        items.TryGetValue(new MongoId("65e080be269cbd5c5005e529"), out var altPockets);
        items.TryGetValue(new MongoId(svmId), out var svmPockets);

        if (ssConfig.AllItems is bool ModAllItems && ModAllItems)
        {
            if (defaultPockets?.Properties?.Slots != null)
            {
                foreach (var x in defaultPockets.Properties.Slots)
                {
                    if (x?.Properties?.Filters != null)
                    {
                        foreach (var y in x.Properties.Filters)
                        {
                            y.Filter?.UnionWith([
                                "54009119af1c881c07000029"
                            ]);
                        }
                    }
                }
            }
            if (altPockets?.Properties?.Slots != null)
            {
                foreach (var x in altPockets.Properties.Slots)
                {
                    if (x?.Properties?.Filters != null)
                    {
                        foreach (var y in x.Properties.Filters)
                        {
                            y.Filter?.UnionWith([
                                "54009119af1c881c07000029"
                            ]);
                        }
                    }
                }
            }
            if (svmPockets?.Properties?.Slots != null)
            {
                foreach (var x in svmPockets.Properties.Slots)
                {
                    if (x?.Properties?.Filters != null)
                    {
                        foreach (var y in x.Properties.Filters)
                        {
                            y.Filter?.UnionWith([
                                "54009119af1c881c07000029"
                            ]);
                        }
                    }
                }
            }
            logger.Info("All items have been added to special slots.");
        }
        else
        {
            if (ssConfig.LimitedItems?.Meds is bool medical && medical)
            {
                IdList.AddRange([
                    "543be5664bdc2dd4348b4569",
                    "5448f39d4bdc2d0a728b4568",
                    "5448f3a14bdc2d27728b4569",
                    "5448f3a64bdc2d60728b456a",
                    "5448f3ac4bdc2dce718b4569",
                    "57864c8c245977548867e7f1"
                ]);
            }
            if (ssConfig.LimitedItems?.Firearms is bool firearms && firearms)
            {
                IdList.AddRange([
                    "5447b5cf4bdc2d65278b4567",
                    "5447b5e04bdc2d62278b4567",
                    "5447b5f14bdc2d61278b4567",
                    "5447b5fc4bdc2d87278b4567",
                    "5447b6094bdc2dc3278b4567",
                    "5447b6194bdc2d67278b4567",
                    "5447b6254bdc2dc3278b4568",
                    "5447bed64bdc2d97278b4568",
                    "5447bedf4bdc2d87278b4568",
                    "5447bee84bdc2dc3278b4569",
                    "617f1ef5e8b54b0998387733"
                ]);
            }
            if (ssConfig.LimitedItems?.FoodAndDrink is bool foodanddrink && foodanddrink)
            {
                IdList.AddRange([
                    "543be6674bdc2df1348b4569",
                    "5448e8d04bdc2ddf718b4569",
                    "5448e8d64bdc2dce718b4568"
                ]);
            }
            if (ssConfig.LimitedItems?.Throwables is bool throwables && throwables)
            {
                IdList.AddRange([
                    "543be6564bdc2df4348b4568"
                ]);
            }
            if (ssConfig.LimitedItems?.BarterItems is bool barteritems && barteritems)
            {
                IdList.AddRange([
                    "5448eb774bdc2d0a728b4567"
                ]);
            }
            if (ssConfig.LimitedItems?.Maps is bool maps && maps)
            {
                IdList.AddRange([
                    "567849dd4bdc2d150f8b456e"
                ]);
            }
            if (ssConfig.LimitedItems?.SecureContainers is bool securecontainers && securecontainers)
            {
                IdList.AddRange([
                    "59db794186f77448bc595262",
                    "5c093ca986f7740a1867ab12",
                    "5857a8b324597729ab0a0e7d",
                    "5c0a794586f77461c458f892",
                    "665ee77ccf2d642e98220bca",
                    "5857a8bc2459772bad15db29",
                    "544a11ac4bdc2d470e8b456a",
                    "664a55d84a90fc2c8a6305c9",
                    "64f6f4c5911bcdfe8b03b0dc"
                ]);
            }
            if (ssConfig.LimitedItems?.Containers is bool containers && containers)
            {
                IdList.AddRange([
                    "5795f317245977243854e041",
                    "5448e53e4bdc2d60728b4567"
                ]);
            }
            if (ssConfig.LimitedItems?.Rigs is bool rigs && rigs)
            {
                IdList.AddRange([
                    "5448e5284bdc2dcb718b4567"
                ]);
            }
            if (ssConfig.LimitedItems?.Armors is bool armors && armors)
            {
                IdList.AddRange([
                    "5448e54d4bdc2dcc718b4568",
                    "57bef4c42459772e8d35a53b"
                ]);
            }
            if (ssConfig.LimitedItems?.RepairKits is bool repairkits && repairkits)
            {
                IdList.AddRange([
                    "616eb7aea207f41933308f46"
                ]);
            }
            if (ssConfig.LimitedItems?.CustomItems is bool customitems && customitems)
            {
                if (ssConfig.CustomIDsList != null)
                {
                    //IdList.AddRange(ssConfig.CustomIDsList.Select(id => new MongoId(id)));

                    foreach (var idStr in ssConfig.CustomIDsList)
                    {
                        try
                        {
                            var mongoId = new MongoId(idStr);
                            IdList.Add(mongoId);
                        }
                        catch
                        {
                            logger.Warning($"Failed to parse MongoId '{idStr}'");
                        }
                    }

                }
                else
                {
                    logger.Warning("CustomItems is enabled but no CustomIDsList is provided in the config.");
                }
            }

            // Add IdList to filters for pockets.
            if (defaultPockets?.Properties?.Slots != null)
            {
                foreach (var x in defaultPockets.Properties.Slots)
                {
                    if (x?.Properties?.Filters != null)
                    {
                        foreach (var y in x.Properties.Filters)
                        {
                            y.Filter?.UnionWith(IdList);
                        }
                    }
                }
            }
            if (altPockets?.Properties?.Slots != null)
            {
                foreach (var x in altPockets.Properties.Slots)
                {
                    if (x?.Properties?.Filters != null)
                    {
                        foreach (var y in x.Properties.Filters)
                        {
                            y.Filter?.UnionWith(IdList);
                        }
                    }
                }
            }
            if (svmPockets?.Properties?.Slots != null)
            {
                foreach (var x in svmPockets.Properties.Slots)
                {
                    if (x?.Properties?.Filters != null)
                    {
                        foreach (var y in x.Properties.Filters)
                        {
                            y.Filter?.UnionWith(IdList);
                        }
                    }
                }
            }
            logger.Info("Limited items have been added to special slots.");
        }

        return Task.CompletedTask;
    }
}


public class ModConfig
{
    public bool AllItems { get; set; }
    public ModLimitedItems? LimitedItems { get; set; }
    public string[]? CustomIDsList { get; set; }
}

public class ModLimitedItems
{
    public bool Meds { get; set; }
    public bool Firearms { get; set; }
    public bool FoodAndDrink { get; set; }
    public bool Throwables { get; set; }
    public bool BarterItems { get; set; }
    public bool Maps { get; set; }
    public bool SecureContainers { get; set; }
    public bool Containers { get; set; }
    public bool Rigs { get; set; }
    public bool Armors { get; set; }
    public bool RepairKits { get; set; }
    public bool CustomItems { get; set; }
}
