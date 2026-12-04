using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbyssalAngler
{
    public sealed class ModEntry : IMod
    {
        private const string ModId = "abyssal_angler";
        private const string StrengthKey = "strength_kg";
        private const string RodLimitKey = "rod_limit_kg";
        private const string RodNameKey = "rod_name";
        private ModLog log;
        private readonly System.Random random = new System.Random();

        private static readonly Rod[] Rods =
        {
            new Rod("rod_basic", "普通钓鱼竿", 10, 200),
            new Rod("rod_fine", "精品钓鱼竿", 50, 2000),
            new Rod("rod_excellent", "优秀钓鱼竿", 100, 8000),
            new Rod("rod_epic", "史诗钓鱼竿", 500, 15000),
            new Rod("rod_legendary", "传说钓鱼竿", 5000, 50000),
            new Rod("rod_mythic", "神话钓鱼竿", 50000, 150000)
        };

        private static readonly Fish[] FishPool =
        {
            new Fish("carp", "巨型鲤鱼", 1, 10, 28),
            new Fish("sturgeon", "白鲟巨物", 8, 80, 14),
            new Fish("bluefin", "蓝旗金枪鱼", 100, 680, 6),
            new Fish("bluefin_leviathan", "巨型蓝旗金枪鱼", 680, 1000, 2),
            new Fish("yellowfin", "黄鳍金枪鱼", 40, 200, 8),
            new Fish("sailfish", "深海旗鱼", 70, 450, 6),
            new Fish("moonray", "月海巨魟", 300, 1800, 3),
            new Fish("void_whale", "虚空鲸鲲", 1000, 9000, 1.2f),
            new Fish("abyssal_kun", "深海巨鲲", 5000, 10000, 0.8f),
            new Fish("star_eater", "噬星古鱼", 10000, 50000, 0.1f)
        };

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            ModHook.OnModItemDirectoryInit += RegisterItems;
        }

        public void OnEnable()
        {
            ModHelper.AddStartingScenario(ModId, ModId + ".angler", title: () => "深空钓客",
                description: () => "猫娘商人留下一张四位数电话名片和一根普通钓鱼竿。以力量挑战巨物，钓鱼不消耗耐力。",
                startWith: new Func<string>[] { () => "普通钓鱼竿（承重 10 kg）", () => "猫娘商人电话名片" },
                onStart: GiveStarterKit,
                tag: () => "深空垂钓", tagTone: StartingScenario.TagTone.Positive);

            ModHelper.AddDebugPanel(ModId, "angler", "深空钓客", new[] { "Fishing", "Shop" });
            ModHelper.AddDebugFunction(ModId, "Fishing", "Open Fishing Ledger", OpenLedger);
            ModHelper.AddDebugFunction(ModId, "Shop", "Open Tackle Shop", OpenShop);
            log.Log("Prototype enabled for Probably Stolen 1.0.0.x / VERSION 100-REV13 target.");
        }

        public void OnDisable()
        {
            ModHook.OnModItemDirectoryInit -= RegisterItems;
            ModHelper.RemoveStartingScenarios(ModId);
            ModHelper.RemoveDebugFunctions(ModId);
        }

        private void RegisterItems(ModItemDirectory directory)
        {
            foreach (Rod rod in Rods)
            {
                Rod captured = rod;
                directory.Add(captured.Id, () => CreateRod(captured));
            }

            directory.Add("merchant_card", CreateMerchantCard);
            directory.Add("fishing_ledger", CreateFishingLedger);
            directory.Add("strength_pill_50", () => CreatePill("strength_pill_50", "微力丹", 50));
            directory.Add("strength_pill_250", () => CreatePill("strength_pill_250", "聚力丹", 250));
            directory.Add("strength_pill_1000", () => CreatePill("strength_pill_1000", "巨力神丹", 1000));

            foreach (Fish fish in FishPool)
            {
                Fish captured = fish;
                directory.Add(captured.Id, () => CreateFish(captured, captured.MinKg));
            }
            log.Log("Registered rods, pills, ledger, merchant card, and fish catalog.");
        }

        private void GiveStarterKit()
        {
            ModHelper.SetModDataInt(ModId, StrengthKey, 10);
            ModHelper.SetModDataInt(ModId, RodLimitKey, 10);
            ModHelper.SetModData(ModId, RodNameKey, "普通钓鱼竿");
            ModHelper.MoveItemToInventory(ModHelper.SpawnItem(ModId + ".rod_basic"));
            ModHelper.MoveItemToInventory(ModHelper.SpawnItem(ModId + ".merchant_card"));
            ModHelper.MoveItemToInventory(ModHelper.SpawnItem(ModId + ".fishing_ledger"));
        }

        private static GameItem CreateRod(Rod rod)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(rod.Id);
            item.name = rod.Name;
            item.shortDescription = "最大承重 " + rod.MaxKg + " kg。售价 " + rod.Price + "。使用可装备。";
            item.flavorText = "深空钓具，规格：" + rod.MaxKg + " kg。";
            item.unitValue = rod.Price;
            item.SetGameItemType(TypeHelper.TOOL);
            item.mayActivateSlotItemFunc = (_, _, _) => true;
            item.onActivateSlotItemFunc = (_, _, _) =>
            {
                ModHelper.SetModDataInt(ModId, RodLimitKey, rod.MaxKg);
                ModHelper.SetModData(ModId, RodNameKey, rod.Name);
            };
            return item;
        }

        private static GameItem CreatePill(string id, string name, int strength)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(id);
            item.name = name;
            item.shortDescription = "永久增加 " + strength + " kg 力量。售价 " + (strength * 20) + "。";
            item.flavorText = "以自身力量挑战更庞大的鱼。";
            item.unitValue = strength * 20;
            item.SetGameItemType(TypeHelper.MEDICAL);
            item.mayActivateSlotItemFunc = (_, _, _) => true;
            item.onActivateSlotItemFunc = (used, _, _) =>
            {
                int current = ModHelper.GetModDataInt(ModId, StrengthKey, 10);
                ModHelper.SetModDataInt(ModId, StrengthKey, current + strength);
                used.Destroy();
            };
            return item;
        }

        private static GameItem CreateFish(Fish fish, float weightKg)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(fish.Id);
            item.name = fish.Name;
            item.shortDescription = "体重 " + weightKg.ToString("0.0") + " kg；重量越大越稀有。";
            item.flavorText = "深空钓获。可保存、出售或加工成丹（加工功能后续完善）。";
            item.unitValue = Math.Max(1, (int)(weightKg * 2));
            item.SetGameItemType(TypeHelper.FOOD);
            return item;
        }

        private static GameItem CreateMerchantCard()
        {
            GameItem item = ItemDirectory.CreateEmptyItem("merchant_card");
            item.name = "猫娘商人电话名片";
            item.shortDescription = "四位数联络号码：" + new System.Random().Next(1000, 10000);
            item.flavorText = "她说随时可以联系她，不过号码似乎每张名片都不一样。";
            item.unitValue = 0;
            item.SetGameItemType(TypeHelper.TOOL);
            return item;
        }

        private static GameItem CreateFishingLedger()
        {
            GameItem item = ItemDirectory.CreateEmptyItem("fishing_ledger");
            item.name = "深空钓鱼手册";
            item.shortDescription = "查看力量、垂钓，或进入渔具商店。";
            item.unitValue = 0;
            item.SetGameItemType(TypeHelper.TOOL);
            item.mayActivateSlotItemFunc = (_, _, _) => true;
            item.onActivateSlotItemFunc = (_, _, _) => OpenLedger();
            return item;
        }

        private static void OpenLedger()
        {
            if (CustomUIManager.Instance == null) return;
            int strength = ModHelper.GetModDataInt(ModId, StrengthKey, 10);
            int rodLimit = ModHelper.GetModDataInt(ModId, RodLimitKey, 10);
            string rodName = ModHelper.GetModData(ModId, RodNameKey, "普通钓鱼竿");
            CustomUIManager.Window(ModId + ".ledger", "深空钓鱼手册", CustomUIManager.LAYER_PAPER)
                .SetSize(460, 350).SetDraggable(true).SetCloseOnEscape(true)
                .AddHeader("渔获与力量")
                .AddLabel("当前力量：" + strength + " kg")
                .AddLabel("装备钓竿：" + rodName + "（承重 " + rodLimit + " kg）")
                .AddButton("抛竿垂钓", CatchFish)
                .AddButton("进入渔具商店", OpenShop)
                .AddButton("关闭", () => CustomUIManager.Instance.CloseWindow(ModId + ".ledger"))
                .Show();
        }

        private static void CatchFish()
        {
            if (CustomUIManager.Instance == null) return;
            int strength = ModHelper.GetModDataInt(ModId, StrengthKey, 10);
            int rodLimit = ModHelper.GetModDataInt(ModId, RodLimitKey, 10);
            Fish fish = ChooseFish();
            float weight = UnityEngine.Random.Range(fish.MinKg, fish.MaxKg);
            int maxCatchable = Math.Min(strength, rodLimit);
            if (weight > maxCatchable)
            {
                CustomUIManager.Window(ModId + ".catch_result", "鱼线绷断了", CustomUIManager.LAYER_PAPER)
                    .SetSize(360, 180).SetDraggable(true)
                    .AddLabel("咬钩的是「" + fish.Name + "」，约 " + weight.ToString("0.0") + " kg。")
                    .AddLabel("需要力量与鱼竿承重都达到鱼的重量。此次未钓起；不消耗耐力。")
                    .AddButton("返回手册", OpenLedger).Show();
                return;
            }

            GameItem catchItem = ModHelper.SpawnItem(ModId + "." + fish.Id);
            if (catchItem != null)
            {
                catchItem.shortDescription = "体重 " + weight.ToString("0.0") + " kg；力量需求 " + weight.ToString("0.0") + " kg。";
                ModHelper.MoveItemToInventory(catchItem);
            }
            CustomUIManager.Window(ModId + ".catch_result", "钓获成功", CustomUIManager.LAYER_PAPER)
                .SetSize(360, 180).SetDraggable(true)
                .AddLabel("钓起了「" + fish.Name + "」，体重 " + weight.ToString("0.0") + " kg！")
                .AddButton("继续钓鱼", OpenLedger).Show();
        }

        private static Fish ChooseFish()
        {
            float total = 0f;
            foreach (Fish fish in FishPool) total += fish.Weight;
            float roll = UnityEngine.Random.Range(0f, total);
            foreach (Fish fish in FishPool)
            {
                roll -= fish.Weight;
                if (roll <= 0f) return fish;
            }
            return FishPool[0];
        }

        private void OpenShop()
        {
            if (CustomUIManager.Instance == null) return;
            List<Rod> stock = new List<Rod>(Rods);
            for (int i = 0; i < stock.Count; i++)
            {
                int j = random.Next(i, stock.Count);
                Rod temp = stock[i]; stock[i] = stock[j]; stock[j] = temp;
            }
            int offerCount = Math.Min(4, stock.Count);
            var window = CustomUIManager.Window(ModId + ".shop", "深空渔具商店", CustomUIManager.LAYER_PAPER)
                .SetSize(480, 420).SetDraggable(true)
                .AddLabel("常驻营业。本次库存随机刷新；价格以信用点结算。")
                .AddLabel("丹药：微力丹 +50 kg / 1,000；聚力丹 +250 kg / 5,000；巨力神丹 +1,000 kg / 20,000。");
            for (int i = 0; i < offerCount; i++)
            {
                Rod rod = stock[i];
                window.AddButton("购买 " + rod.Name + "（" + rod.Price + "）", () => BuyItem(rod.Id, rod.Price));
            }
            window.AddButton("购买微力丹（1,000）", () => BuyItem("strength_pill_50", 1000));
            window.AddButton("购买聚力丹（5,000）", () => BuyItem("strength_pill_250", 5000));
            window.AddButton("购买巨力神丹（20,000）", () => BuyItem("strength_pill_1000", 20000));
            window.AddButton("重新进店刷新库存", OpenShop)
                .AddButton("返回手册", OpenLedger).Show();
        }

        private static void BuyItem(string id, int price)
        {
            // Public API exposes AddCredit but no documented balance getter. Do not debit blindly;
            // a tested credit-balance check will be added after verifying the 100-Rev13 API.
            if (CustomUIManager.Instance == null) return;
            CustomUIManager.Window(ModId + ".purchase_note", "购买暂不可用", CustomUIManager.LAYER_PAPER)
                .SetSize(400, 180).SetDraggable(true)
                .AddLabel("商品价格已记录为 " + price + "。需要先用 VERSION 100-REV13 程序集确认信用点余额 API，避免错误扣款或负余额。")
                .AddButton("返回商店", OpenShop).Show();
        }

        private sealed class Rod
        {
            public readonly string Id; public readonly string Name; public readonly int MaxKg; public readonly int Price;
            public Rod(string id, string name, int maxKg, int price) { Id = id; Name = name; MaxKg = maxKg; Price = price; }
        }

        private sealed class Fish
        {
            public readonly string Id; public readonly string Name; public readonly float MinKg; public readonly float MaxKg; public readonly float Weight;
            public Fish(string id, string name, float minKg, float maxKg, float weight) { Id = id; Name = name; MinKg = minKg; MaxKg = maxKg; Weight = weight; }
        }
    }
}
