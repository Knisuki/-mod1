# 深空钓客（Abyssal Angler）

独立钓鱼玩法 Mod 的开发工程。它不依赖 `DuckKing.dll`，只使用 Probably Stolen 提供的模组 API。当前目标游戏版本：**VERSION 100-REV13**。

## 已确认的平衡要求

- 鱼竿最大承重：普通 10 kg、精品 50 kg、优秀 100 kg、史诗 500 kg、传说 5,000 kg、神话 50,000 kg。
- 鱼竿售价：基础 200、精品 2,000、优秀 8,000、史诗 15,000、传说 50,000、神话 150,000。
- 单颗丹药的力量增幅不超过 1,000 kg；按效果线性定价，1,000 kg 丹药售价 20,000。
- 商店始终可访问，每次访问随机刷新库存。
- 钓鱼不耗耐力；是否成功由当前力量与鱼的随机体重决定。
- 独立渔具商店、水族馆、鱼箱和鱼丹均属于此 Mod，不修改或依赖其他 Mod。

## 工程与构建

工程使用 `netstandard2.1`，引用游戏安装目录中的 `Probably Stolen_Data/Managed` 程序集。设置 `GameDir` 指向含有 `Probably Stolen.exe` 的目录后构建：

```powershell
dotnet build .\src\AbyssalAngler.csproj -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen"
```

输出 DLL 后，将 `manifest.xml`、`AbyssalAngler.dll` 和资源目录放在：

```text
<GameDir>\Mods\AbyssalAngler\
```

还未通过 VERSION 100-REV13 的本机游戏程序集执行编译或游戏内测试。请勿把游戏 DLL、游戏本体或其他付费资源提交到仓库。

## 版本与接口注意事项

游戏开发指南支持自定义夜间地点和面板、模组物品注册、起始方案、自定义 UI 和按局存档数据。当前先使用这些公开 API；渔具店通过常驻夜间地点进入，店内每次打开刷新随机库存。正式编译前需用目标版本程序集验证清单游戏版本写法、货币余额读取与扣款、物品交互回调签名。不要在未验证时覆盖已有存档或上传 DLL。

## 开发状态

此工程是独立 Mod 的可构建起点和玩法规格；鱼类内容、游戏内钓鱼交互和水族馆系统还需在本机针对目标版本编译并迭代验证。