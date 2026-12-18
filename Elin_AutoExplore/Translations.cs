namespace Elin_AutoExplore;

public static class Translations
{
    public const string HarvestingMode = "Harvesting mode";
    public const string MiningMode = "Mining mode";
    public const string HarvestingAndMiningMode = "Harvesting and mining mode";
    public const string ExploringMode = "Exploring mode";

    public const string StopOwnLand = "StopOwnLand";
    public const string StopInventoryFull = "StopInventoryFull";
    public const string StopDrowning = "StopDrowning";
    public const string StopHungry = "StopHungry";
    public const string StopNoFood = "StopNoFood";
    public const string StopEnemyInSight = "StopEnemyInSight";
    public const string StopChestTooHard = "StopChestTooHard";
    public const string StopAtShrine = "StopAtShrine";
    public const string StopNothingToDo = "StopNothingToDo";
    public const string StopLowHealth = "StopLowHealth";

    public static string GetTranslation(string id)
    {
        var lang = EClass.core.config.lang;

        return lang switch
        {
            "JP" => id switch
            {
                AutoExploreConfigUi.Name => "オートエクスプローラー設定",
                nameof(AutoExplorerConfig.HandleFighting) => "オートエクスプローラーは戦闘を処理するべきですか？",
                nameof(AutoExplorerConfig.HandleHarvestables) => "オートエクスプローラーは収穫物を処理するべきですか？",
                nameof(AutoExplorerConfig.HandleMineables) => "オートエクスプローラーは鉱石を処理するべきですか？",
                nameof(AutoExplorerConfig.HandleTraps) => "罠を解除するべきですか？（オフなら罠を避けて進みます）",
                nameof(AutoExplorerConfig.HandleShrines) => "オートエクスプローラーは神殿を処理するべきですか？",
                nameof(AutoExplorerConfig.StopAtMaterialShrine) => "素材（ハンマー）の祠の隣で停止するべきですか？",
                nameof(AutoExplorerConfig.StopAtArmorShrine) => "防具の祠の隣で停止するべきですか？",
                nameof(AutoExplorerConfig.HandleStatues) => "オートエクスプローラーは神像を使用するべきですか？",
                nameof(AutoExplorerConfig.HandleChests) => "オートエクスプローラーは宝箱を解錠して回収するべきですか？",
                nameof(AutoExplorerConfig.AutoDescend) => "フロアを攻略したら次の階に降りるべきですか？",
                nameof(AutoExplorerConfig.AllowOnOwnLand) => "自分の土地（拠点・牧草地）でも動作するべきですか？",
                nameof(AutoExplorerConfig.UseMeditation) => "オートエクスプローラーは瞑想を使用するべきですか？",
                nameof(AutoExplorerConfig.HandleHunger) => "オートエクスプローラーは食事を摂るべきですか？",
                nameof (AutoExplorerConfig.MinMP) => "瞑想を開始する最小MP",
                nameof(AutoExplorerConfig.MinHP) => "瞑想を開始する最小HP",
                nameof(AutoExplorerConfig.CombatStopHP) => "戦闘を中止するHP（%）",
                nameof(AutoExplorerConfig.CombatStopCountsMP) => "マナの体：HPにMPを含めるべきですか？",
                HarvestingMode => "収穫モード",
                MiningMode => "鉱業モード",
                HarvestingAndMiningMode => "収穫と鉱業モード",
                ExploringMode => "探索モード",
                StopOwnLand => "オートエクスプローラー：自分の土地では無効です（設定で有効にできます）。",
                StopInventoryFull => "オートエクスプローラー停止：荷物が重すぎます。",
                StopDrowning => "オートエクスプローラー停止：溺れています。",
                StopHungry => "オートエクスプローラー停止：空腹です（自動食事は無効）。",
                StopNoFood => "オートエクスプローラー停止：空腹ですが食べられる物がありません。",
                StopEnemyInSight => "オートエクスプローラー停止：敵（{0}）が見えます（戦闘は無効）。",
                StopChestTooHard => "オートエクスプローラー停止：{0}の鍵は難しすぎます。",
                StopAtShrine => "オートエクスプローラー停止：{0}の隣です。",
                StopNothingToDo => "オートエクスプローラー：もうやることがありません。",
                StopLowHealth => "オートエクスプローラー停止：体力が低すぎて戦えません。",
                _ => "error",
            },
            "CN" => id switch
            {
                AutoExploreConfigUi.Name => "自动探索设置",
                nameof(AutoExplorerConfig.HandleFighting) => "自动探索是否应处理战斗？",
                nameof(AutoExplorerConfig.HandleHarvestables) => "自动探索是否应处理可收获物？",
                nameof(AutoExplorerConfig.HandleMineables) => "自动探索是否应处理可挖掘物？",
                nameof(AutoExplorerConfig.HandleTraps) => "自动探索是否应解除陷阱？（关闭时绕开陷阱）",
                nameof(AutoExplorerConfig.HandleShrines) => "自动探索是否应处理神殿？",
                nameof(AutoExplorerConfig.StopAtMaterialShrine) => "自动探索是否应停在材料（锤子）神殿旁？",
                nameof(AutoExplorerConfig.StopAtArmorShrine) => "自动探索是否应停在防具神殿旁？",
                nameof(AutoExplorerConfig.HandleStatues) => "自动探索是否应使用神像？",
                nameof(AutoExplorerConfig.HandleChests) => "自动探索是否应撬锁并拾取宝箱？",
                nameof(AutoExplorerConfig.AutoDescend) => "清理楼层后是否应下到下一层？",
                nameof(AutoExplorerConfig.AllowOnOwnLand) => "自动探索是否应在自己的领地（据点、牧场）工作？",
                nameof(AutoExplorerConfig.UseMeditation) => "自动探索是否应使用冥想？",
                nameof(AutoExplorerConfig.HandleHunger) => "自动探索是否应吃食物？",
                nameof(AutoExplorerConfig.MinMP) => "开始冥想的最低MP",
                nameof(AutoExplorerConfig.MinHP) => "开始冥想的最低HP",
                nameof(AutoExplorerConfig.CombatStopHP) => "停止战斗的HP（%）",
                nameof(AutoExplorerConfig.CombatStopCountsMP) => "魔力之躯：是否将MP计入HP？",
                HarvestingMode => "收获模式",
                MiningMode => "采矿模式",
                HarvestingAndMiningMode => "收获和采矿模式",
                ExploringMode => "探索模式",
                StopOwnLand => "自动探索：在自己的领地上已关闭（可在设置中开启）。",
                StopInventoryFull => "自动探索已停止：负重过多。",
                StopDrowning => "自动探索已停止：正在溺水。",
                StopHungry => "自动探索已停止：饥饿（自动进食已关闭）。",
                StopNoFood => "自动探索已停止：饥饿但没有可吃的食物。",
                StopEnemyInSight => "自动探索已停止：看到敌人（{0}）（战斗已关闭）。",
                StopChestTooHard => "自动探索已停止：{0}的锁太难撬开。",
                StopAtShrine => "自动探索已停在{0}旁。",
                StopNothingToDo => "自动探索：没有可做的事了。",
                StopLowHealth => "自动探索已停止：生命值过低，无法继续战斗。",
                _ => "error",
            },
            "ZHTW" => id switch
            {
                AutoExploreConfigUi.Name => "自動探索設置",
                nameof(AutoExplorerConfig.HandleFighting) => "自動探索是否應處理戰鬥？",
                nameof(AutoExplorerConfig.HandleHarvestables) => "自動探索是否應處理可收穫物？",
                nameof(AutoExplorerConfig.HandleMineables) => "自動探索是否應處理可挖掘物？",
                nameof(AutoExplorerConfig.HandleTraps) => "自動探索是否應解除陷阱？（關閉時繞開陷阱）",
                nameof(AutoExplorerConfig.HandleShrines) => "自動探索是否應處理神殿？",
                nameof(AutoExplorerConfig.StopAtMaterialShrine) => "自動探索是否應停在材料（錘子）神殿旁？",
                nameof(AutoExplorerConfig.StopAtArmorShrine) => "自動探索是否應停在防具神殿旁？",
                nameof(AutoExplorerConfig.HandleStatues) => "自動探索是否應使用神像？",
                nameof(AutoExplorerConfig.HandleChests) => "自動探索是否應撬鎖並拾取寶箱？",
                nameof(AutoExplorerConfig.AutoDescend) => "清理樓層後是否應下到下一層？",
                nameof(AutoExplorerConfig.AllowOnOwnLand) => "自動探索是否應在自己的領地（據點、牧場）工作？",
                nameof(AutoExplorerConfig.UseMeditation) => "自動探索是否應使用冥想？",
                nameof(AutoExplorerConfig.HandleHunger) => "自動探索是否應吃食物？",
                nameof(AutoExplorerConfig.MinMP) => "開始冥想的最低MP",
                nameof(AutoExplorerConfig.MinHP) => "開始冥想的最低HP",
                nameof(AutoExplorerConfig.CombatStopHP) => "停止戰鬥的HP（%）",
                nameof(AutoExplorerConfig.CombatStopCountsMP) => "魔力之軀：是否將MP計入HP？",
                HarvestingMode => "收穫模式",
                MiningMode => "採礦模式",
                HarvestingAndMiningMode => "收穫和採礦模式",
                ExploringMode => "探索模式",
                StopOwnLand => "自動探索：在自己的領地上已關閉（可在設置中開啟）。",
                StopInventoryFull => "自動探索已停止：負重過多。",
                StopDrowning => "自動探索已停止：正在溺水。",
                StopHungry => "自動探索已停止：飢餓（自動進食已關閉）。",
                StopNoFood => "自動探索已停止：飢餓但沒有可吃的食物。",
                StopEnemyInSight => "自動探索已停止：看到敵人（{0}）（戰鬥已關閉）。",
                StopChestTooHard => "自動探索已停止：{0}的鎖太難撬開。",
                StopAtShrine => "自動探索已停在{0}旁。",
                StopNothingToDo => "自動探索：沒有可做的事了。",
                StopLowHealth => "自動探索已停止：生命值過低，無法繼續戰鬥。",
                _ => "error",
            },
            _ => id switch
            {
                AutoExploreConfigUi.Name => "AutoExplore Settings",
                nameof(AutoExplorerConfig.HandleFighting) => "Should AutoExplore handle fighting?",
                nameof(AutoExplorerConfig.HandleHarvestables) => "Should AutoExplore handle harvestables?",
                nameof(AutoExplorerConfig.HandleMineables) => "Should AutoExplore handle mineables?",
                nameof(AutoExplorerConfig.HandleTraps) => "Should AutoExplore disarm traps? (off: walk around them)",
                nameof(AutoExplorerConfig.HandleShrines) => "Should AutoExplore handle shrines?",
                nameof(AutoExplorerConfig.StopAtMaterialShrine) => "Should AutoExplore stop next to material (hammer) shrines?",
                nameof(AutoExplorerConfig.StopAtArmorShrine) => "Should AutoExplore stop next to armor shrines?",
                nameof(AutoExplorerConfig.HandleStatues) => "Should AutoExplore use god statues?",
                nameof(AutoExplorerConfig.HandleChests) => "Should AutoExplore lockpick and loot chests?",
                nameof(AutoExplorerConfig.AutoDescend) => "Should AutoExplore descend when the floor is cleared?",
                nameof(AutoExplorerConfig.AllowOnOwnLand) => "Should AutoExplore work on your own land (home, meadow)?",
                nameof(AutoExplorerConfig.UseMeditation) => "Should AutoExplore use meditation?",
                nameof(AutoExplorerConfig.HandleHunger) => "Should AutoExplore eat food?",
                nameof(AutoExplorerConfig.MinMP) => "Minimum MP to start meditation",
                nameof(AutoExplorerConfig.MinHP) => "Minimum HP to start meditation",
                nameof(AutoExplorerConfig.CombatStopHP) => "Stop fighting below HP %",
                nameof(AutoExplorerConfig.CombatStopCountsMP) => "Mana Body: count MP with HP for that limit?",
                HarvestingMode => "Harvesting mode",
                MiningMode => "Mining mode",
                HarvestingAndMiningMode => "Harvesting and mining mode",
                ExploringMode => "Exploring mode",
                StopOwnLand => "AutoExplore is off on your own land. You can turn it on in the AutoExplore settings.",
                StopInventoryFull => "AutoExplore stopped: you are carrying too much.",
                StopDrowning => "AutoExplore stopped: you are drowning.",
                StopHungry => "AutoExplore stopped: you are hungry (auto-eat is off).",
                StopNoFood => "AutoExplore stopped: you are hungry and have nothing to eat.",
                StopEnemyInSight => "AutoExplore stopped: enemy in sight ({0}), and fighting is off.",
                StopChestTooHard => "AutoExplore stopped: the lock on {0} is too hard to pick.",
                StopAtShrine => "AutoExplore stopped next to {0}.",
                StopNothingToDo => "AutoExplore: nothing left to do.",
                StopLowHealth => "AutoExplore stopped: health too low to keep fighting.",
                _ => "error",
            },
        };
    }
}
