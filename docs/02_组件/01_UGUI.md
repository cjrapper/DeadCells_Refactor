# UGUI

> 最后更新：2026-12-09
>
> 阅读顺序：**是什么 → Canvas → 布局 → 控件 → 遮罩 → 排查**。
> RectTransform 的细节在 `02_Transform与RectTransform.md`，性能在 `03_UGUI性能与合批.md`。

---

## 一、UGUI 是什么

### UGUI 的整体结构：一个 UI 要能显示，需要什么东西

#### 四件套（缺一不可）

```
场景
├── Canvas                     ← 必须。所有 UI 都必须挂在 Canvas 下
│   ├── CanvasScaler           ← 分辨率适配（Canvas 会自动带）
│   ├── GraphicRaycaster       ← 让 UI 能被点击（Canvas 会自动带）
│   └── 你的 UI 元素...
└── EventSystem                ← 必须。没有它，UI 收不到任何点击
    └── StandaloneInputModule  ← 自动带
```

**四个东西各管什么：**

| 东西 | 管什么 | 没有会怎样 |
|---|---|---|
| **Canvas** | 决定 UI 怎么渲染、在哪个排序层 | UI 完全不显示 |
| **CanvasScaler** | 分辨率变化时怎么缩放 | UI 在不同分辨率下大小乱套 |
| **GraphicRaycaster** | 把鼠标/触摸位置翻译成"点到了哪个 UI" | 按钮点不动 |
| **EventSystem** | 事件分发中枢 | 所有 UI 交互失效 |

> **最容易漏的是 `EventSystem`** —— 它不在 Canvas 下，是场景里独立的一个物体。
> 症状很典型：**按钮画得出来，但点了没反应**。

#### CanvasScaler 的两种常用模式

| 模式 | 效果 | 什么时候用 |
|---|---|---|
| **Constant Pixel Size** | UI 大小固定像素 | 只在一种分辨率上跑 |
| **Scale With Screen Size** | 按参考分辨率等比缩放 | **绝大多数游戏用这个** |

**选 Scale With Screen Size 时两个关键参数：**
- **Reference Resolution**：设计稿分辨率（比如 1920×1080）
- **Match**：0 = 只按宽度缩放，1 = 只按高度缩放，0.5 = 折中

> 你的项目现在用哪种，**去场景里点开 Canvas 看一眼**。

#### Canvas 三种渲染模式

| 模式 | 渲染方式 | 需要相机 | 特点 |
|---|---|---|---|
| **Screen Space - Overlay** | 直接画到屏幕，**永远最上层** | **不需要** | 不受任何相机影响，最简单 |
| **Screen Space - Camera** | 画到指定相机前方的一个平面 | **需要** | 会被 3D 物体遮挡；可设 `Plane Distance` |
| **World Space** | Canvas 变成场景里的 3D 物体 | **需要** | 可被遮挡 / 缩放 / 旋转；VR、血条、名牌用 |

> **Overlay 为什么不需要相机**：它由 UI 系统**直接画到屏幕缓冲**，不经过任何相机的视锥和投影。
> 换句话说，它不是"被相机看见"，是"直接贴到屏幕上"。

#### 渲染顺序（谁盖谁）

**从粗到细，三层决定：**

| 层级 | 排序依据 | 说明 |
|---|---|---|
| ① **不同 Canvas 之间** | Canvas 的 `Sorting Layer` → `Order in Layer` | `Order` 数字大的在上 |
| ② **同一个 Canvas 内** | **Hierarchy 顺序** | **越靠下 → 越后画 → 越在上层** |
| ③ 特殊需求 | Canvas 勾 `Override Sorting` | 单独指定排序 |

**记住这条就够了**：**同一个 Canvas 里，Hierarchy 越靠下越在上面。**

> **实践含义**：
> 想让某个元素盖住别人 → 把它在 Hierarchy 里**往下拖**（或者用 `transform.SetAsLastSibling()`）。
>
> **反直觉点**：这里的"下"是**层级列表的下面**，不是"屏幕下方"。

### 四件套（所有 UI 元素都是这四步）

```csharp
// ① 创建物体 + 挂组件（UI 必须有 RectTransform）
GameObject go = new GameObject("名字", typeof(RectTransform), typeof(Image));
// ② 挂到父级 —— 第二个参数必须是 false
go.transform.SetParent(parent, false);
// ③ 设布局（锚点/尺寸）—— 代码 new 出来的锚点是默认值，不设会跑到屏幕角落
RectTransform rt = go.GetComponent<RectTransform>();
rt.anchorMin = Vector2.zero;
rt.anchorMax = Vector2.one;
rt.offsetMin = Vector2.zero;
rt.offsetMax = Vector2.zero;
// ④ 设外观
Image img = go.GetComponent<Image>();
img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
```

**记住这个骨架，换组件类型就是换 `typeof(...)`。**

### 那四行代码里每个符号到底是什么（初学者最容易糊的地方）

#### `new GameObject("名字", typeof(RectTransform), typeof(Image))`

**这一行干三件事：**
1. 在场景里**创建一个新物体**，命名为 "名字"
2. 给它挂 **RectTransform** 组件
3. 给它挂 **Image** 组件

`typeof(X)` = "X 这个类型"。传给构造函数就是"顺便帮我挂上它"。

**完全等价于：**
```csharp
GameObject go = new GameObject("名字");
go.AddComponent<RectTransform>();
go.AddComponent<Image>();
```

**`RectTransform` 为什么必须：**

| | 说明 |
|---|---|
| 每个物体天生带 `Transform` | 管位置 / 旋转 / 缩放 |
| UI 元素需要 `RectTransform` | 它**继承自** `Transform`，多了锚点 / 轴心 / 尺寸 |
| **一个物体只能有一个变换组件** | 不能既是 Transform 又是 RectTransform |

> 创建时指定 `typeof(RectTransform)`，就是**让 Unity 直接给你 UI 那套**。
> 只写 `new GameObject("x")` 拿到的是普通 Transform，**不算 UI 物体**。

#### `GameObject` vs `gameObject`

| 写法 | 是什么 |
|---|---|
| `GameObject`（大写 G） | **类型**（类名） |
| `gameObject`（小写 g） | **MonoBehaviour 的属性**，指向"**这个脚本挂的那个物体**" |

> `gameObject` 只是"脚本自己所在的位置"。
> **不代表"在它里面创建的物体会自动成为子物体"** —— 那个要自己 `SetParent`。

#### `go.transform` 不是"获取位置"

```
go.transform          → 拿到 Transform 组件
go.transform.position → 才是位置
```

**Transform 管三样**：位置、旋转、缩放。

#### `SetParent(parent, false)` 里的 `parent` 是谁

**`parent` 是方法参数，值由调用者决定 —— 不是固定的。**

```csharp
// 在 CreateRow 里，实际传的是 content
row.transform.SetParent(content, false);
```

**关键：新创建的物体默认在场景根目录**

```csharp
new GameObject("Row", ...)   // ← 直接挂场景根上，和 Canvas 平级
```

**它不在任何 Canvas 下 → 所以不显示。** 必须 `SetParent` 才能挂进 UI 树。

> **"挂脚本的物体是父节点"这个理解是错的。** 父节点是你自己指定的。

#### `GetComponent<RectTransform>()` 为什么还要"获取"

**要改一个组件的属性，必须先拿到它的引用。**

`new GameObject(...)` 返回的是 **`GameObject`（容器）**，不是组件。所以要 `GetComponent` 才能拿到组件对象。

```csharp
RectTransform rt = go.GetComponent<RectTransform>();   // 先在 go 上找到它
rt.anchorMin = ...;                                     // 才能改它
```

#### 小结：五个符号的关系

```
go                  → 一个 GameObject（场景里的"容器"）
go.transform        → 它的 Transform / RectTransform 组件
go.GetComponent<T>() → 拿到它身上某个组件
gameObject          → 当前脚本所在的 GameObject
transform           → 当前脚本所在物体的 Transform
```

---


<!-- 来源：知识库_Unity运行时UI速查.md L435-503 -->


---

## 二、布局

### Layout Group 三兄弟 ★★

| 组件 | 排列方式 |
|---|---|
| **Horizontal Layout Group** | 水平一行 |
| **Vertical Layout Group** | 垂直一列 |
| **Grid Layout Group** | **网格（二维，行列）** |

#### Grid 的三个不同点（这就是题目问的）
1. **二维**排列，要指定 `Cell Size`（格子大小）和 `Constraint`（约束行数还是列数）
2. **子物体尺寸由 Grid 强制指定**，不看子物体自己的 preferred size
3. 而 Horizontal / Vertical 会**参考子物体的 preferred size** 来排布

三者通常配合 **Layout Element**（指定 preferred/min 尺寸）和 **Content Size Fitter**（让父容器自适应内容）一起用。

---


<!-- 来源：知识库_Unity运行时UI速查.md L160-197 -->

### 布局组件（元素多了别手摆）

#### 三个 Layout Group

| 组件 | 排列 |
|---|---|
| `HorizontalLayoutGroup` | 从左往右 |
| `VerticalLayoutGroup` | 从上往下 |
| `GridLayoutGroup` | 网格（行列） |

**关键参数：**
- `Spacing` —— 元素间距
- `Padding` —— 四边内边距
- `Child Alignment` —— 整体对齐
- `Child Force Expand` —— 是否让子元素撑满

**用法**：父物体挂它，子元素**不用管位置**，按添加顺序自动排。

#### `ContentSizeFitter` —— 让容器自动变大

挂在**容器**上，设 `Vertical Fit = Preferred Size` → **容器高度跟着内容自动长**。

**典型组合**：
```
Scroll View
└── Viewport（带 Mask）
    └── Content（VerticalLayoutGroup + ContentSizeFitter）
        ├── 项目1
        ├── 项目2
        └── ...
```

#### `LayoutElement` —— 给单个元素指定尺寸要求

挂在**子元素**上，设 `Preferred Width / Height`、`Min`、`Flexible`。

配合 Layout Group 用 —— 让 Layout Group 知道"这个元素想要多大"。

#### 什么时候用布局组件

| 情况 | 用什么 |
|---|---|
| 元素少（2~3 个）、位置固定 | **手动设锚点**（简单直接） |
| 元素数量会变、要滚动 | **Layout Group + ContentSizeFitter** |
| 网格状（背包格子） | **GridLayoutGroup** |

> **布局组件有代价**：它每帧可能重算（Layout Rebuild），元素多时耗性能。
> **元素少就别用**，手动摆更快。

---


<!-- 来源：知识库_概念补漏_类成员与布局.md L413-472 -->

### 布局的两种常用姿势

#### 铺满父级（背景、遮罩）

```csharp
rt.anchorMin = Vector2.zero;
rt.anchorMax = Vector2.one;
rt.offsetMin = Vector2.zero;
rt.offsetMax = Vector2.zero;
```

#### 锚定到父级中心，按坐标摆（列表项、按钮）

```csharp
rt.anchorMin = new Vector2(0.5f, 0.5f);
rt.anchorMax = new Vector2(0.5f, 0.5f);
rt.pivot     = new Vector2(0.5f, 0.5f);
rt.anchoredPosition = new Vector2(0f, -60f);   // 相对父级中心
rt.sizeDelta = new Vector2(300f, 40f);         // 宽高
```

> **不设中心锚点的话，`anchoredPosition` 的含义是不确定的** —— 你会以为自己写了 (0,0)，结果元素飞出屏幕。

### UGUI 行内布局：三个元素怎么摆

**你的疑问**："左区有两个元素，那不就得算比例了吗？"

**不一定。有三种策略，按"元素数量会不会变"来选：**

#### 策略 A：固定位置（元素少、不会变）

```
名字   anchoredPosition.x = 16,  sizeDelta.x = 200
限购   anchoredPosition.x = 230, sizeDelta.x = 100
价格   anchoredPosition.x = 340, sizeDelta.x = 80
按钮   锚右，anchoredPosition.x = -16
```

**特点**：全部锚左侧 / 右侧，位置写死。
**加元素**：要改后面所有元素的 x。
**适合**：就这几个，永远不变。

#### 策略 B：分区（比例分割）

```
左区    anchorMin = (0, 0), anchorMax = (0.65, 1)   ← 占 65% 宽度
右区    anchorMin = (0.65, 0), anchorMax = (1, 1)   ← 占 35%
```

**特点**：**这才是"按比例"** —— 父级变宽，两个区按比例一起变。
**加元素**：要重新分配百分比。
**适合**：元素分组清晰、数量固定。

#### 策略 C：Horizontal Layout Group（元素数量会变）

- 父物体挂 `HorizontalLayoutGroup`，设 `spacing`、`padding`、`childAlignment`
- 子物体不用管位置，**按添加顺序自动从左往右排**
- 配合 `LayoutElement` 指定各自的 `preferredWidth`

**特点**：**加减元素完全不用改代码。**
**适合**：列表、动态生成的行。

#### 怎么选

| 你的情况 | 选 |
|---|---|
| 行内就 3 个固定元素 | **A**（最省事） |
| 要按比例拉伸、分组明确 | **B** |
| 元素数量会变（比如以后加"限购""库存"） | **C** |

> **"比例"和"锚点"不是一回事**：
> - **锚点**表达的是"相对父级哪个位置"
> - **比例**是锚点的一种特殊用法（min 和 max 分开，形成拉伸）

#### 行容器到底是什么

**是一个"坐标系 + 移动单位"。**

- 它不是"按比例摆放"的 —— 子元素默认按**自己的锚点**定位
- 它的真正价值：**让这一行的所有东西能被整体移动**（改行容器的 y，里面全跟着走）


---

## 三、控件

### 三种最常用元素

#### 纯色底板（Image）

```csharp
GameObject go = new GameObject("Bg", typeof(RectTransform), typeof(Image));
go.transform.SetParent(parent, false);
Image img = go.GetComponent<Image>();
img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
// 锚点铺满父级（同上）
```

> **`Image` 不给 `sprite` 也能显示** —— 它画一个纯色矩形，颜色就是 `color`。做底板完全够用。

#### 文字（TextMeshProUGUI）

```csharp
GameObject go = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
go.transform.SetParent(parent, false);
TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
text.text = "SHOP";          // ⚠️ 必须英文（字体没有中文字形，中文变方块）
text.fontSize = 30;
text.color = Color.white;
text.alignment = TextAlignmentOptions.Center;
```

#### 按钮（Image + Button）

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

### 什么时候别自己写，用 `UIFactory`

项目里 `Assets/_Scripts/UIFactory.cs` 已经把上面这些封装好了：

| 方法 | 干什么 |
|---|---|
| `CreatePanel(parent, name, bgColor, bg)` | 建一个铺满父级的底板 |
| `CreateText(parent, name, content, size)` | 建文字（自动居中锚点） |
| `CreateButton(parent, name, label, onClick)` | 建按钮（自动带点击音） |
| `Center(rt, pos, size)` | 把 RectTransform 锚到父级中心 |
| `ClearChildren(parent)` | 清空子物体（刷新列表用） |

**建议：自己手写一遍搞懂原理，之后就用工厂方法。** 手写是为了"知道里面发生了什么"，用工厂是为了"省时间"。

### 滚动视图（ScrollRect）

#### 标准结构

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

#### 关键设置

| 组件 | 设置 |
|---|---|
| `ScrollRect` | `Horizontal=false` / `Vertical=true`；`Movement Type=Elastic` |
| `Viewport` | 加 **`RectMask2D`**（性能好）或 `Mask` |
| `Content` | 锚点**顶部拉伸**、`pivot=(0.5,1)`；加 `ContentSizeFitter` 垂直=Preferred Size |

#### 现在需要吗

**你现在不需要** —— 物品就几个，直接列出来就行。

**什么时候需要**：物品/道具超过 8~10 个，一屏放不下时。

### 两种刷新模式的完整例子

#### 模式 A：固定元素 —— 场景建好，代码只改内容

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

#### 模式 B：动态列表 —— 代码创建，清空重建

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

#### 怎么选

| 问题 | 用哪个 |
|---|---|
| 数量固定、永远 1 个？ | **A**（场景建 + 改文字） |
| 数量会变（0~N）？ | **B**（代码建 + 重建） |

> **两个都对，用错场景才错。**
> 你今天给金币做的那套（场景建 + 挂 Text + 改文字）**是标准做法，别改**。


---

## 四、遮罩

### Mask 与模板测试 ★★★

#### 一句话结论
**Mask 用模板测试（Stencil Test），支持任意形状但打断合批；RectMask2D 用 CPU 算矩形裁剪，只支持矩形但不打断合批。**

| | **Mask** | **RectMask2D** |
|---|---|---|
| 原理 | **模板测试（Stencil Test）** | **CPU 计算矩形裁剪区**，通过 shader 的 `_ClipRect` 丢弃区域外像素 |
| 支持形状 | **任意**（用一张 Sprite 决定形状） | **只能矩形** |
| 性能 | **打断合批**，产生额外 DrawCall | **不打断合批**，性能更好 |
| 适用 | 圆形头像、异形遮罩 | 列表、滚动视图 |

#### 关键：模板测试 ≠ 深度测试

| | 深度测试 ZTest | **模板测试 Stencil Test** |
|---|---|---|
| 缓冲区 | 深度缓冲（每像素存深度值） | **模板缓冲（每像素存 8 位整数）** |
| 作用 | 决定**谁遮挡谁**（前后关系） | 决定**某个像素能不能被画** |
| 用途 | 3D 遮挡剔除 | **遮罩、描边、传送门、UI 裁剪** |

> ⚠️ 面经里那位候选人就是把**模板测试说成了深度测试**，面试官引导两次都没反应过来。**这两个别搞混。**

#### Mask 用模板测试的工作过程
1. 遮罩图片先渲染，往模板缓冲写入一个参考值（比如 1）
2. 子物体渲染时设置"**只在模板值等于 1 的像素上绘制**"
3. 于是子物体只在遮罩形状内显示，超出部分被丢弃

**为什么 Mask 会打断合批**：它需要额外的材质和渲染步骤来写模板缓冲，破坏了 UGUI 的合批条件。

### Mask 与 RectMask2D（复习 + 实操）

| | `Mask` | `RectMask2D` |
|---|---|---|
| 原理 | **模板测试** | CPU 算矩形裁剪 |
| 形状 | **任意**（靠一张图） | **只能矩形** |
| 性能 | 打断合批 | **不打断合批** |

**实操建议**：**滚动视图、列表裁剪一律用 `RectMask2D`**；只有"异形遮罩"（圆形头像）才用 `Mask`。

---


<!-- 来源：知识库_Unity运行时UI速查.md L790-872 -->

### 场景题：方图显示成圆形头像 ★★★

#### 三种方案，按优劣排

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

#### 必须主动说出来的一句
> "**`RectMask2D` 做不了这个**，它只能裁矩形，圆形必须用 `Mask` 或者自定义 Shader。"

这句话是这道题的**得分点** —— 它在考你知不知道两种 Mask 的边界。

---


<!-- 来源：知识库_Unity运行时UI速查.md L120-159 -->


---

## 五、排查与实践

### 踩过的坑（都是真金白银）

| 坑 | 后果 | 正解 |
|---|---|---|
| `SetParent(parent)` 没传 `false` | 位置跑偏、缩放被拉 | **必须传 `false`** |
| 忘了设 RectTransform 锚点 | UI 飞到屏幕角落，像"没显示" | 显式设锚点 |
| **用 `SetActive(false)` 整个面板来表达"隐藏"** | 面板的 `Update` 不跑、按键失效 | **只隐藏内容子物体，面板本体保持激活** |
| 文字写中文 | 显示成方块 | 运行时文字一律英文 |
| 父级链上没有 `Canvas` | 完全不渲染 | 确认父级能追到 Canvas |
| `[serializedfield]` 小写 | 编译不过 | `[SerializeField]`，两个大写字头 |

---


<!-- 来源：知识库_Unity运行时UI速查.md L270-341 -->

### UI 不显示：完整排查清单

**分两类查，别混着猜。**

#### A 类：根本没建出来

| 查什么 | 怎么查 |
|---|---|
| **刷新代码跑了吗** | 在 `Refresh()` 第一行打日志，看 Console |
| **开局刷新了吗** | ⚠️ **`OnEnable` 注册了监听 ≠ 初始化过** |
| **事件签名对吗** | `AddListener<int>` 必须配 `Broadcast(x, int)`，**不匹配就静默失效** |
| **订阅的事件对吗** | 消耗品变化发的是 `InventoryChange`，不是 `CoinChange` |

#### B 类：建了但看不见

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

#### ★ 黄金模式：初始化 + 订阅，缺一不可

```
启动时：主动调一次 Refresh()        ← 保证初始状态正确
变化时：事件回调里调 Refresh()       ← 保证后续同步
```

**只做后者 → 开局是空的；只做前者 → 后续不更新。**

---


<!-- 来源：知识库_Unity运行时UI速查.md L710-753 -->

### 调试 UI 不显示的三层法

1. **`Update` 跑没跑** → 在这一帧都刷的日志，看 Console 滚不滚
2. **按键读到没** → 日志挪进 `if(GetKeyDown)` 里面
3. **`Open` 执行了吗** → 日志 + Hierarchy 里看物体是否 active

**日志打在"你怀疑的前一步"，不是打在结论上。**

---


<!-- 来源：知识库_Unity运行时UI速查.md L342-380 -->

### 你项目里的四套 UI 做法对照

| 面板 | 模式 | 为什么 |
|---|---|---|
| `UIManager`（血条/金币） | A 固定元素 | 位置固定，只改数字 |
| `ShopPanel` | B 动态列表 | 商品数量可变 |
| `PlayerHUD` | B 动态列表 | 物品/武器数量可变 |
| `EnemyHealthBar` | 代码建（每个敌人一个） | 跟着敌人走 |

**看懂这张表，你就知道"什么时候该用哪种"。**

---


<!-- 来源：知识库_Unity与实习合并.md L367-379 -->

> 其余常考点（Raycast Target / Overdraw / Text 性能 / Mask 对比）已在
> `03_UGUI性能与合批.md` 里展开，这里不重复。

