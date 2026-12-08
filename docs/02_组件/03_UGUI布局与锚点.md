# UGUI 布局与锚点

> 最后更新：2026-12-08
>
> 四种锚点组合 / Layout Group / ScrollRect 之前的布局基础

---

<!-- 来源：知识库_C#与Unity八股精讲.md L589-605 -->
## 4.3 Layout Group 三兄弟 ★★

| 组件 | 排列方式 |
|---|---|
| **Horizontal Layout Group** | 水平一行 |
| **Vertical Layout Group** | 垂直一列 |
| **Grid Layout Group** | **网格（二维，行列）** |

### Grid 的三个不同点（这就是题目问的）
1. **二维**排列，要指定 `Cell Size`（格子大小）和 `Constraint`（约束行数还是列数）
2. **子物体尺寸由 Grid 强制指定**，不看子物体自己的 preferred size
3. 而 Horizontal / Vertical 会**参考子物体的 preferred size** 来排布

三者通常配合 **Layout Element**（指定 preferred/min 尺寸）和 **Content Size Fitter**（让父容器自适应内容）一起用。

---


<!-- 来源：知识库_Unity运行时UI速查.md L160-197 -->
## 三、布局的两种常用姿势

### 铺满父级（背景、遮罩）

```csharp
rt.anchorMin = Vector2.zero;
rt.anchorMax = Vector2.one;
rt.offsetMin = Vector2.zero;
rt.offsetMax = Vector2.zero;
```

### 锚定到父级中心，按坐标摆（列表项、按钮）

```csharp
rt.anchorMin = new Vector2(0.5f, 0.5f);
rt.anchorMax = new Vector2(0.5f, 0.5f);
rt.pivot     = new Vector2(0.5f, 0.5f);
rt.anchoredPosition = new Vector2(0f, -60f);   // 相对父级中心
rt.sizeDelta = new Vector2(300f, 40f);         // 宽高
```

> **不设中心锚点的话，`anchoredPosition` 的含义是不确定的** —— 你会以为自己写了 (0,0)，结果元素飞出屏幕。

---

## 四、踩过的坑（都是真金白银）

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
## 八、四种锚点组合（覆盖 90% 的场景）

**记住这四张牌，写 UI 时挑一张。**

### ① 铺满父级（背景、遮罩）

```csharp
rt.anchorMin = Vector2.zero;     // (0,0)
rt.anchorMax = Vector2.one;      // (1,1)
rt.offsetMin = Vector2.zero;
rt.offsetMax = Vector2.zero;
```

### ② 顶部居中（标题）

```csharp
rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
rt.pivot     = new Vector2(0.5f, 1f);
rt.sizeDelta = new Vector2(宽, 高);
rt.anchoredPosition = new Vector2(0f, -20f);
```

### ③ 顶部 + 横向拉伸（列表的一行）

```csharp
rt.anchorMin = new Vector2(0f, 1f);
rt.anchorMax = new Vector2(1f, 1f);
rt.pivot     = new Vector2(0.5f, 1f);
rt.sizeDelta = new Vector2(0f, 行高);      // ★ x=0 表示"和父级一样宽"
rt.anchoredPosition = new Vector2(0f, -y);
```

### ④ 贴某一侧（行内的元素）

| 贴哪 | `anchorMin` = `anchorMax` | `pivot` | `anchoredPosition` |
|---|---|---|---|
| 左边 | `(0, 0.5)` | `(0, 0.5)` | `(左距, 0)` |
| 右边 | `(1, 0.5)` | `(1, 0.5)` | `(-右距, 0)` |
| 左上 | `(0, 1)` | `(0, 1)` | `(左距, -上距)` |

> **不变的规则**：`anchorMin == anchorMax` → 钉在一个点，`pivot` 决定元素往哪一边长。

## 什么时候用哪张牌（最实用的一张表）

| 场景 | 用哪张 | 为什么 |
|---|---|---|
| **背景 / 遮罩 / 全屏内容区** | ① 铺满 | 要跟着屏幕伸缩 |
| **面板标题** | ② 顶部居中 | 大小固定，贴顶中间 |
| **列表的一行** | ③ 顶部 + 横向拉伸 | 宽度跟父级走，高度固定 |
| **行内的名字（左）/ 价格（右）** | ④ 贴侧 | 大小固定，贴边 |
| **HUD 左上角的文字** | ④ 贴角 `(0,1)` | 大小固定，贴左上 |
| **跟着右下角的小按钮** | ④ 贴角 `(1,1)` | 大小固定，贴右下 |

**判断流程只有三步：**

```
1. 它的大小要不要跟着父级变？
     要   → ① 铺满 或 ③ 横向拉伸
     不要 → 继续

2. 固定大小的话，贴在父级哪个位置？
     中间 → ② 顶部居中 / 居中
     边上 → ④ 贴侧

3. 元素往哪个方向长？
     → 决定 pivot
```

> **别背数字，背"判断流程"。** 数字是流程的结果。

---


<!-- 来源：知识库_Unity运行时UI速查.md L381-413 -->
## 十、把重复的锚点代码封起来

**每次写 UI 都要重复 4~6 行锚点，这是最大的疲劳来源。**

**抽一个自己的方法：**

```csharp
private RectTransform CreateRow(string text, float y)
{
    TextMeshProUGUI t = UIFactory.CreateText(content, "Row", text, 18);
    RectTransform rt = t.rectTransform;
    rt.anchorMin = new Vector2(0f, 1f);
    rt.anchorMax = new Vector2(0f, 1f);
    rt.pivot     = new Vector2(0f, 1f);
    rt.sizeDelta = new Vector2(200f, 24f);
    rt.anchoredPosition = new Vector2(8f, -y);
    return rt;
}
```

**之后每加一行就只是一行调用：**

```csharp
CreateRow("POTION x3", 0f);
CreateRow("SWORD ▶",  26f);
CreateRow("KEY x2",   52f);
```

> **这才是写 UI 的正确姿势** —— 不是每次都手写锚点，而是**抽工具**。
> 一次写对，后面全是复制一行调用。

---


<!-- 来源：知识库_Unity运行时UI速查.md L659-709 -->
# 十四、布局组件（元素多了别手摆）

## 14.1 三个 Layout Group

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

## 14.2 `ContentSizeFitter` —— 让容器自动变大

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

## 14.3 `LayoutElement` —— 给单个元素指定尺寸要求

挂在**子元素**上，设 `Preferred Width / Height`、`Min`、`Flexible`。

配合 Layout Group 用 —— 让 Layout Group 知道"这个元素想要多大"。

## 14.4 什么时候用布局组件

| 情况 | 用什么 |
|---|---|
| 元素少（2~3 个）、位置固定 | **手动设锚点**（简单直接） |
| 元素数量会变、要滚动 | **Layout Group + ContentSizeFitter** |
| 网格状（背包格子） | **GridLayoutGroup** |

> **布局组件有代价**：它每帧可能重算（Layout Rebuild），元素多时耗性能。
> **元素少就别用**，手动摆更快。

---


<!-- 来源：知识库_概念补漏_类成员与布局.md L413-472 -->
## 四、UGUI 行内布局：三个元素怎么摆

**你的疑问**："左区有两个元素，那不就得算比例了吗？"

**不一定。有三种策略，按"元素数量会不会变"来选：**

### 策略 A：固定位置（元素少、不会变）

```
名字   anchoredPosition.x = 16,  sizeDelta.x = 200
限购   anchoredPosition.x = 230, sizeDelta.x = 100
价格   anchoredPosition.x = 340, sizeDelta.x = 80
按钮   锚右，anchoredPosition.x = -16
```

**特点**：全部锚左侧 / 右侧，位置写死。
**加元素**：要改后面所有元素的 x。
**适合**：就这几个，永远不变。

### 策略 B：分区（比例分割）

```
左区    anchorMin = (0, 0), anchorMax = (0.65, 1)   ← 占 65% 宽度
右区    anchorMin = (0.65, 0), anchorMax = (1, 1)   ← 占 35%
```

**特点**：**这才是"按比例"** —— 父级变宽，两个区按比例一起变。
**加元素**：要重新分配百分比。
**适合**：元素分组清晰、数量固定。

### 策略 C：Horizontal Layout Group（元素数量会变）

- 父物体挂 `HorizontalLayoutGroup`，设 `spacing`、`padding`、`childAlignment`
- 子物体不用管位置，**按添加顺序自动从左往右排**
- 配合 `LayoutElement` 指定各自的 `preferredWidth`

**特点**：**加减元素完全不用改代码。**
**适合**：列表、动态生成的行。

### 怎么选

| 你的情况 | 选 |
|---|---|
| 行内就 3 个固定元素 | **A**（最省事） |
| 要按比例拉伸、分组明确 | **B** |
| 元素数量会变（比如以后加"限购""库存"） | **C** |

> **"比例"和"锚点"不是一回事**：
> - **锚点**表达的是"相对父级哪个位置"
> - **比例**是锚点的一种特殊用法（min 和 max 分开，形成拉伸）

### 行容器到底是什么

**是一个"坐标系 + 移动单位"。**

- 它不是"按比例摆放"的 —— 子元素默认按**自己的锚点**定位
- 它的真正价值：**让这一行的所有东西能被整体移动**（改行容器的 y，里面全跟着走）

---

