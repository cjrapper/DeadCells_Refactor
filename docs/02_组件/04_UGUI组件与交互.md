# UGUI 组件与交互

> 最后更新：2026-12-08
>
> Image / Text / Button / Mask / ScrollRect / 刷新模式

---

<!-- 来源：知识库_C#与Unity八股精讲.md L606-660 -->
## 4.4 Mask 与模板测试 ★★★

### 一句话结论
**Mask 用模板测试（Stencil Test），支持任意形状但打断合批；RectMask2D 用 CPU 算矩形裁剪，只支持矩形但不打断合批。**

| | **Mask** | **RectMask2D** |
|---|---|---|
| 原理 | **模板测试（Stencil Test）** | **CPU 计算矩形裁剪区**，通过 shader 的 `_ClipRect` 丢弃区域外像素 |
| 支持形状 | **任意**（用一张 Sprite 决定形状） | **只能矩形** |
| 性能 | **打断合批**，产生额外 DrawCall | **不打断合批**，性能更好 |
| 适用 | 圆形头像、异形遮罩 | 列表、滚动视图 |

### 关键：模板测试 ≠ 深度测试

| | 深度测试 ZTest | **模板测试 Stencil Test** |
|---|---|---|
| 缓冲区 | 深度缓冲（每像素存深度值） | **模板缓冲（每像素存 8 位整数）** |
| 作用 | 决定**谁遮挡谁**（前后关系） | 决定**某个像素能不能被画** |
| 用途 | 3D 遮挡剔除 | **遮罩、描边、传送门、UI 裁剪** |

> ⚠️ 面经里那位候选人就是把**模板测试说成了深度测试**，面试官引导两次都没反应过来。**这两个别搞混。**

### Mask 用模板测试的工作过程
1. 遮罩图片先渲染，往模板缓冲写入一个参考值（比如 1）
2. 子物体渲染时设置"**只在模板值等于 1 的像素上绘制**"
3. 于是子物体只在遮罩形状内显示，超出部分被丢弃

**为什么 Mask 会打断合批**：它需要额外的材质和渲染步骤来写模板缓冲，破坏了 UGUI 的合批条件。

---

## 4.5 场景题：方图显示成圆形头像 ★★★

### 三种方案，按优劣排

**方案一：美术直接出圆形图（带 alpha 透明）**
- 最简单，零代码
- ❌ 边缘容易有锯齿；每个头像都要单独出图

**方案二：圆形 Sprite + `Mask` 组件**
- 放一个圆形 Image 挂 `Mask`，头像作为它的子物体，用**模板测试**裁剪
- ❌ **打断合批**，多一个 DrawCall

**方案三：自定义 Shader（最优）**
- 在片元着色器里算 UV 到中心的距离，超出半径直接 `clip()` 丢弃
- 还能顺手做**边缘抗锯齿**（按距离插值 alpha）
- ✅ **不打断合批，性能最好**，可复用到所有头像

### 必须主动说出来的一句
> "**`RectMask2D` 做不了这个**，它只能裁矩形，圆形必须用 `Mask` 或者自定义 Shader。"

这句话是这道题的**得分点** —— 它在考你知不知道两种 Mask 的边界。

---


<!-- 来源：知识库_Unity运行时UI速查.md L120-159 -->
## 二、三种最常用元素

### 纯色底板（Image）

```csharp
GameObject go = new GameObject("Bg", typeof(RectTransform), typeof(Image));
go.transform.SetParent(parent, false);
Image img = go.GetComponent<Image>();
img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
// 锚点铺满父级（同上）
```

> **`Image` 不给 `sprite` 也能显示** —— 它画一个纯色矩形，颜色就是 `color`。做底板完全够用。

### 文字（TextMeshProUGUI）

```csharp
GameObject go = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
go.transform.SetParent(parent, false);
TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
text.text = "SHOP";          // ⚠️ 必须英文（字体没有中文字形，中文变方块）
text.fontSize = 30;
text.color = Color.white;
text.alignment = TextAlignmentOptions.Center;
```

### 按钮（Image + Button）

```csharp
GameObject go = new GameObject("Btn", typeof(RectTransform), typeof(Image), typeof(Button));
go.transform.SetParent(parent, false);
go.GetComponent<Image>().color = new Color(0.25f, 0.3f, 0.45f, 1f);
Button btn = go.GetComponent<Button>();
btn.onClick.AddListener(() => { /* 点击后干什么 */ });
```

**按钮的文字是它的子物体**，再对 `go.transform` 调一次创建文字的流程。

---


<!-- 来源：知识库_Unity运行时UI速查.md L198-223 -->
## 五、什么时候别自己写，用 `UIFactory`

项目里 `Assets/_Scripts/UIFactory.cs` 已经把上面这些封装好了：

| 方法 | 干什么 |
|---|---|
| `CreatePanel(parent, name, bgColor, bg)` | 建一个铺满父级的底板 |
| `CreateText(parent, name, content, size)` | 建文字（自动居中锚点） |
| `CreateButton(parent, name, label, onClick)` | 建按钮（自动带点击音） |
| `Center(rt, pos, size)` | 把 RectTransform 锚到父级中心 |
| `ClearChildren(parent)` | 清空子物体（刷新列表用） |

**建议：自己手写一遍搞懂原理，之后就用工厂方法。** 手写是为了"知道里面发生了什么"，用工厂是为了"省时间"。

---

## 六、调试 UI 不显示的三层法

1. **`Update` 跑没跑** → 在这一帧都刷的日志，看 Console 滚不滚
2. **按键读到没** → 日志挪进 `if(GetKeyDown)` 里面
3. **`Open` 执行了吗** → 日志 + Hierarchy 里看物体是否 active

**日志打在"你怀疑的前一步"，不是打在结论上。**

---


<!-- 来源：知识库_Unity运行时UI速查.md L342-380 -->
## 九、UI 不显示：完整排查清单

**分两类查，别混着猜。**

### A 类：根本没建出来

| 查什么 | 怎么查 |
|---|---|
| **刷新代码跑了吗** | 在 `Refresh()` 第一行打日志，看 Console |
| **开局刷新了吗** | ⚠️ **`OnEnable` 注册了监听 ≠ 初始化过** |
| **事件签名对吗** | `AddListener<int>` 必须配 `Broadcast(x, int)`，**不匹配就静默失效** |
| **订阅的事件对吗** | 消耗品变化发的是 `InventoryChange`，不是 `CoinChange` |

### B 类：建了但看不见

| 查什么 | 怎么查 |
|---|---|
| 父物体激活吗 | Hierarchy 图标亮/灰 |
| 锚点设了吗 | Inspector 里看 Anchor / Pivot |
| `sizeDelta` 够大吗 | 太小会换行或被裁 |
| 文字内容非空吗 | `text` 是 `""` 就什么都不显示 |
| 颜色透明度 | `color.a == 0` / 全黑 → 看不见 |
| 被盖住了 | Hierarchy 越靠**下** = 越后画 = 越在上层 |

> **实战踩坑记录**：`Awake` 建了容器、`OnEnable` 注册了监听，
> **但没有一行代码在开局时调 `Refresh()`**
> → 结果是"只有深色背景，一个字都没有"，而且不报错。

### ★ 黄金模式：初始化 + 订阅，缺一不可

```
启动时：主动调一次 Refresh()        ← 保证初始状态正确
变化时：事件回调里调 Refresh()       ← 保证后续同步
```

**只做后者 → 开局是空的；只做前者 → 后续不更新。**

---


<!-- 来源：知识库_Unity运行时UI速查.md L710-753 -->
# 十五、滚动视图（ScrollRect）

## 15.1 标准结构

```
Scroll View（ScrollRect）
├── Viewport（Image + Mask 或 RectMask2D）
│   └── Content（Layout Group + ContentSizeFitter）
│       └── 一堆项目
└── Scrollbar（可选）
```

- **`ScrollRect`** 挂在根上，`Content` 字段指向 `Content`
- **`Viewport`** 决定"能看见哪一块"，超出的被裁掉
- **`Content`** 是真正的内容容器，里面放项目

## 15.2 关键设置

| 组件 | 设置 |
|---|---|
| `ScrollRect` | `Horizontal=false` / `Vertical=true`；`Movement Type=Elastic` |
| `Viewport` | 加 **`RectMask2D`**（性能好）或 `Mask` |
| `Content` | 锚点**顶部拉伸**、`pivot=(0.5,1)`；加 `ContentSizeFitter` 垂直=Preferred Size |

## 15.3 现在需要吗

**你现在不需要** —— 物品就几个，直接列出来就行。

**什么时候需要**：物品/道具超过 8~10 个，一屏放不下时。

---

# 十六、Mask 与 RectMask2D（复习 + 实操）

| | `Mask` | `RectMask2D` |
|---|---|---|
| 原理 | **模板测试** | CPU 算矩形裁剪 |
| 形状 | **任意**（靠一张图） | **只能矩形** |
| 性能 | 打断合批 | **不打断合批** |

**实操建议**：**滚动视图、列表裁剪一律用 `RectMask2D`**；只有"异形遮罩"（圆形头像）才用 `Mask`。

---


<!-- 来源：知识库_Unity运行时UI速查.md L790-872 -->
# 十八、两种刷新模式的完整例子

## 模式 A：固定元素 —— 场景建好，代码只改内容

**适合：血条、金币数、分数** —— 数量永远 1 个，位置固定。

```csharp
// 场景里已经有：Canvas/CoinText（一个 TextMeshProUGUI）
private TextMeshProUGUI coinText;

void Awake()
{
    coinText = transform.Find("CoinText").GetComponent<TextMeshProUGUI>();
}

void OnEnable()
{
    EventCenter.Instance.AddListener<int>(EventCenter.EventType.CoinChange.ToString(), UpdateCoinText);
}

void OnDisable()
{
    EventCenter.Instance.RemoveListener<int>(EventCenter.EventType.CoinChange.ToString(), UpdateCoinText);
}

void UpdateCoinText(int value)
{
    coinText.text = value.ToString();     // ← 只改文字，不重建
}
```

**优点**：零 GC、零 Rebuild、简单。
**缺点**：UI 元素得在场景里摆好（项目规范允许 `transform.Find`）。

## 模式 B：动态列表 —— 代码创建，清空重建

**适合：物品列表、武器列表、商品列表** —— 数量会变。

```csharp
void Refresh()
{
    // ① 清空（永远倒序！）
    for (int i = content.childCount - 1; i >= 0; i--)
        Destroy(content.GetChild(i).gameObject);

    // ② 重建
    float y = 0f;
    foreach (var slot in inventory.Slots)
    {
        CreateRow($"{slot.itemData.itemName} x{slot.count}", y);
        y += 26f;
    }
}
```

**优点**：数量随便变，代码简单。
**缺点**：每次全重建（元素多时费性能）。

## 怎么选

| 问题 | 用哪个 |
|---|---|
| 数量固定、永远 1 个？ | **A**（场景建 + 改文字） |
| 数量会变（0~N）？ | **B**（代码建 + 重建） |

> **两个都对，用错场景才错。**
> 你今天给金币做的那套（场景建 + 挂 Text + 改文字）**是标准做法，别改**。

---

# 十九、你项目里的四套 UI 做法对照

| 面板 | 模式 | 为什么 |
|---|---|---|
| `UIManager`（血条/金币） | A 固定元素 | 位置固定，只改数字 |
| `ShopPanel` | B 动态列表 | 商品数量可变 |
| `PlayerHUD` | B 动态列表 | 物品/武器数量可变 |
| `EnemyHealthBar` | 代码建（每个敌人一个） | 跟着敌人走 |

**看懂这张表，你就知道"什么时候该用哪种"。**

---


<!-- 来源：知识库_Unity与实习合并.md L367-379 -->
## 3.5 UGUI 其他常考点
- **Raycast Target**：不需要点击的 Image/Text 关掉 Raycast Target（否则每个 UI 元素都参与射线检测，点击时遍历开销大）
- **Mask vs RectMask2D**：Mask 基于模板缓冲（强制拆分网格、打断合批、开销大）；RectMask2D 基于矩形裁剪（不打断合批，性能好）——能用 RectMask2D 就别用 Mask
- **Overdraw**：半透明 UI 叠太多层 = 同像素画多次；控制层级深度
- **Text 性能**：Text 变化触发顶点重建（最贵的 Rebuild）；TextMeshPro 的字体图集更省（SDF 字体 + 图集常驻）
- **Canvas 的三种渲染模式**：Screen Space Overlay（最常用，UI 永远在最上）、Screen Space Camera（跟随相机、可做 UI 特效）、World Space（世界内 UI，血条/飘字）
- **UI 缩放**：CanvasScaler 的 Scale With Screen Size 做多分辨率适配（参考分辨率 + 匹配模式）

## 3.6 GUI 选型对比
UGUI（原生、集成度高、性能一般、开发效率一般）vs FairyGUI（第三方、独立编辑器、性能优秀、开发效率极高、跨引擎、学习成本高、适合中大型项目/可玩广告/小游戏）

---

