using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Utils;
using System.Reflection;
using WTTServerCommonLib.Models;
using Path = System.IO.Path;
using SOCOM.Utilities;

namespace SOCOM.Traders;

[Injectable(TypePriority = OnLoadOrder.TraderRegistration + 2)]
public class SOCOM(
    ModHelper modHelper,
    ImageRouter imageRouter,
    TraderConfig traderConfig,
    RagfairConfig ragfairConfig,
    TimeUtil timeUtil,
    SOCOMTraderHelper traderHelper,
    WTTServerCommonLib.WTTServerCommonLib wttCommon
)
    : IOnLoad
{
    private readonly TraderConfig _traderConfig = traderConfig;
    private readonly RagfairConfig _ragfairConfig = ragfairConfig;

    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        // A path to the mods files we use below
        var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

        // A relative path to the trader icon to show
        var traderImagePath = Path.Combine(pathToMod, "res/socom.png");

        // The base json containing trader settings we will add to the server
        var traderBase = modHelper.GetJsonDataFromFile<TraderBase>(pathToMod, "db/TraderSOCOM/base.json");
        TraderIds.Add("SOCOM", traderBase.Id);

        // Create a helper class and use it to register our traders image/icon + set its stock refresh time
        imageRouter.AddRoute(traderBase.Avatar.Replace(".png", ""), traderImagePath);
        traderHelper.SetTraderUpdateTime(_traderConfig, traderBase, timeUtil.GetHoursAsSeconds(1), timeUtil.GetHoursAsSeconds(2));

        // Add our trader to the config file, this lets it be seen by the flea market
        _ragfairConfig.Traders.TryAdd(traderBase.Id, true);

        // Add our trader (with no items yet) to the server database
        // An 'assort' is the term used to describe the offers a trader sells, it has 3 parts to an assort
        // 1: The item
        // 2: The barter scheme, cost of the item (money or barter)
        // 3: The Loyalty level, what rep level is required to buy the item from trader
        traderHelper.AddTraderWithEmptyAssortToDb(traderBase);

        // Add localisation text for our trader to the database so it shows to people playing in different languages
        traderHelper.AddTraderToLocales(traderBase, "SOCOM", "DevGru SOCOM JSOC Armory");

        // Get the assort data from JSON
        var assort = modHelper.GetJsonDataFromFile<TraderAssort>(pathToMod, "db/TraderSOCOM/assort.json");

        // Save the data we loaded above into the trader we've made
        traderHelper.OverwriteTraderAssort(traderBase.Id, assort);

        // Test 15B: use WTT CommonLib 3.0.6 public quest API after trader registration.
        // WTT CommonLib loads quest definitions, locales and quest assort from db/CustomQuests.
        await wttCommon.CustomQuestService.CreateCustomQuests(Assembly.GetExecutingAssembly(), "db/CustomQuests");

        // Custom placement zones are registered separately from quest definitions.
        await wttCommon.CustomQuestZoneService.CreateCustomQuestZones(Assembly.GetExecutingAssembly(), "db/CustomQuestZones");
    }
}
