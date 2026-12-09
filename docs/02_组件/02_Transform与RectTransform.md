# Transform 与 RectTransform

> 最后更新：2026-12-09
>
> `RectTransform` 继承自 `Transform`，所以先看 Transform 再看 RectTransform。
> 渲染层级排序（Sorting Layer / Order）不在这里 —— 属于 UGUI 的 Canvas 排序，见 `01_UGUI.md`。

---

## 一、Transform 的三组属性

| 属性 | 含义 |
|---|---|
| `position` / `localPosition` | 世界坐标 / 相对于父物体 |
| `rotation` / `localRotation` | 同上 |
| `lossyScale` / `localScale` | 世界缩放 / 局部缩放 |

### ⚠️ 三个高频坑

1. **改 `position` 之后再改父物体 → 位置会变**（因为 `position` 是世界坐标，父变了世界坐标要保持就得重算）
2. **`localScale` 会叠加父级的缩放**，所以子物体的"实际大小"= `lossyScale`
3. **非等比缩放 + 旋转 → 会出现斜切（Shear）**，Unity 不显示但物理/边框会歪

---

### 父子关系

```csharp
child.transform.SetParent(parent, false);   // false = 保持本地坐标
child.transform.SetParent(parent, true);    // true  = 保持世界坐标（位置会算成对应值）
```

**惯性思维陷阱**：`SetParent(p)` 不传第二个参数时默认 `true`，UI 里会出问题（缩放被拉、位置跑偏）。

---

## 二、RectTransform

> **继承关系**：`RectTransform : Transform`。它多了锚点、轴心、尺寸那一套，**UI 元素必须是 RectTransform**。

### RectTransform 与 Transform 的区别 ★★★

#### 一句话结论
**`RectTransform` 继承自 `Transform`，多出来的那个"位置"是 `anchoredPosition` —— 相对锚点的位置。**

| 成员 | 含义 |
|---|---|
| **`anchoredPosition`** | ★ **相对于锚点的位置**（像素）—— 就是"多出来的那个位置" |
| `anchorMin` / `anchorMax` | 锚点，归一化 0~1，相对父 RectTransform |
| `pivot` | 自身轴心，归一化坐标 |
| `sizeDelta` | 尺寸。锚点重合时 = 实际大小；锚点分开时 = 相对父级的差值 |
| `offsetMin` / `offsetMax` | 相对锚点的四边偏移 |

#### 三个"位置"必须分清
- `position` → **世界坐标**
- `localPosition` → 相对**父物体**
- `anchoredPosition` → 相对**锚点** ← **UI 布局用这个**

#### UI 自适应的原理
靠 `anchorMin` / `anchorMax`：**锚点重合 → 固定大小；锚点分开 → 随父级拉伸。**

---


<!-- 来源：知识库_Unity运行时UI速查.md L504-658 -->

### RectTransform 完整解剖

> 这一节是 UGUI 的核心。**理解它，UI 就不神秘了。**

#### 六个关键属性

```
        ┌─────────────── 父级 ───────────────┐
        │                                     │
        │   anchorMin ●                       │
        │             ╎                       │
        │             ╎  anchorMax ●          │
        │             ╎             ╎         │
        │           ┌─╂─────────────╂─┐       │
        │           │ ╎   元素      ╎ │       │
        │           │ ╎      ↑      ╎ │       │
        │           │ ╎    pivot    ╎ │       │
        │           └─╂─────────────╂─┘       │
        │             ╎             ╎         │
        └─────────────────────────────────────┘
```

| 属性 | 是什么 | 归一化坐标 |
|---|---|---|
| `anchorMin` / `anchorMax` | **锚点** —— 元素"挂"在父级的哪个位置 | `(0,0)`=左下，`(1,1)`=右上 |
| `pivot` | **轴心** —— 元素自己的"原点"在哪 | `(0,0)`=左下，`(1,1)`=右上 |
| `sizeDelta` | **尺寸**（含义随锚点变，见下） | 像素 |
| `anchoredPosition` | **轴心**相对**锚点**的偏移 | 像素 |
| `offsetMin` / `offsetMax` | 左下/右上角相对锚点的偏移（拉伸模式用） | 像素 |

#### 核心规则：锚点重合 or 分开

**这一条搞懂，UGUI 就通了一半。**

##### ★ 先用两个比喻建立直觉

| 锚点状态 | 形象理解 |
|---|---|
| **重合** | 元素是**一张便签**，用**一颗图钉**钉在墙上某一点 |
| **分开** | 元素是**一块橡皮布**，**四个角**被钉在墙上四个位置 |

- **父级变大** → 便签**大小不变**（位置参照点换了）；橡皮布被**拉大**
- **尺寸谁说了算** → 便签看 `sizeDelta`；橡皮布看"两颗钉子之间的距离"

##### 情况 A：`anchorMin == anchorMax`（锚点重合 = 便签）

```
锚点 (0.5, 1) = 父级顶部中间那个点
```

- **元素大小固定**（`sizeDelta` 就是实际宽高）
- `anchoredPosition` = **轴心**离那个点的距离
- 父级改变大小 → 元素**跟着那个点移动**，但**大小不变**

**例子**：标题
```csharp
anchorMin = anchorMax = (0.5, 1);
pivot = (0.5, 1);
sizeDelta = (200, 40);
anchoredPosition = (0, -20);
```
→ 200×40 的框，**顶边**在父级顶边下方 20 像素，水平居中。

##### 情况 B：`anchorMin ≠ anchorMax`（锚点分开 = 橡皮布）

```
   父级左上角                         父级右上角
      anchorMin ●─────────────────● anchorMax
                │    橡皮布       │
                │  （四角被钉住）  │
      offsetMin ●                 ● offsetMax
       (左下角)   └─────────────────┘   (右上角)
   父级左下角                         父级右下角
```

- **元素大小跟着父级变**（四个角固定在父级的四个位置）
- `sizeDelta` 的含义变成 **"和父级的差值"**
  - `sizeDelta.x = 0` → **宽度 = 父级宽度**
  - `sizeDelta.x = -40` → 宽度比父级小 40
- 调四边间距用 **`offsetMin` / `offsetMax`**，比 `anchoredPosition` 直观

| 属性 | 对应哪个角 |
|---|---|
| `offsetMin` | 元素的**左下角**相对 `anchorMin` 的偏移 |
| `offsetMax` | 元素的**右上角**相对 `anchorMax` 的偏移 |

> **一句话**：**锚点分开时，你调的不是"元素多大"，而是"四个角各离父级的角多远"。**

#### 什么时候用哪个（这张表最实用）

| 需求 | 用哪种 | 典型例子 |
|---|---|---|
| 跟着父级一起伸缩，铺满整块 | **分开**：`(0,0)`→`(1,1)` + offset 0 | 背景、遮罩、滚动内容区 |
| 固定大小，贴父级某个位置 | **重合**：`min = max` + `pivot` | 标题、按钮、行内文字 |
| 宽度跟着父级、高度固定 | **横向分开、纵向重合** | 列表的一行 |
| 跟着父级右下角、大小不变 | **重合在 `(1,1)`** | 右下角按钮 |

> **判断顺序**：
> 1. **它的大小要不要跟着父级变？** 要 → 分开；不要 → 重合
> 2. **如果要固定大小，贴哪？** 决定 `anchorMin = anchorMax` 填多少
> 3. **元素往哪个方向长？** 决定 `pivot`

#### 完整算例（拿纸跟着算一遍）

**父级 600 × 400。**

##### 例 1：左上角一个小框

```csharp
anchorMin = anchorMax = (0, 1);    // 重合 → 钉在父级左上
pivot     = (0, 1);                // 轴心在元素左上
sizeDelta = (200, 100);
anchoredPosition = (10, -20);
```

**结果**：
- 元素宽 **200**、高 **100**（锚点重合，sizeDelta 就是实际尺寸）
- 元素**左上角**在父级左上角**往右 10、往下 20**
- 所以占据范围：x 从 10 到 210，y 从 -20 到 -120

##### 例 2：四边留边的全屏框

```csharp
anchorMin = (0, 0);                // 分开 → 拉伸
anchorMax = (1, 1);
offsetMin = (10, 20);              // 左下角 → 父级左下 + (10, 20)
offsetMax = (-10, -20);            // 右上角 → 父级右上 + (-10, -20)
```

**结果**：
- 宽度 = 600 - 10 - 10 = **580**
- 高度 = 400 - 20 - 20 = **360**
- 此时 `sizeDelta` 会显示成 `(-20, -40)` —— **这就是"和父级的差值"**

> **验证方法**：设完去 Inspector 看 Width/Height 对不对，一眼就知道锚点算得对不对。

#### 三个"位置"别搞混

| 属性 | 相对谁 | 什么时候用 |
|---|---|---|
| `position` | **世界坐标** | 一般不用（UI 都在 Canvas 里） |
| `localPosition` | **父物体** | 偶尔用 |
| **`anchoredPosition`** | **锚点** | **UI 布局基本都用这个** |

#### `sizeDelta` 的两种含义（最容易搞错）

| 锚点状态 | `sizeDelta` 的意思 |
|---|---|
| 重合 | **实际宽高** |
| 分开（拉伸） | **和父级的差值**（0 = 一样大） |

> **所以判断一个元素"为什么大小不对"，第一件事是看它的锚点是重合还是分开。**

### 四种锚点组合（覆盖 90% 的场景）

**记住这四张牌，写 UI 时挑一张。**

#### ① 铺满父级（背景、遮罩）

```csharp
rt.anchorMin = Vector2.zero;     // (0,0)
rt.anchorMax = Vector2.one;      // (1,1)
rt.offsetMin = Vector2.zero;
rt.offsetMax = Vector2.zero;
```

#### ② 顶部居中（标题）

```csharp
rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
rt.pivot     = new Vector2(0.5f, 1f);
rt.sizeDelta = new Vector2(宽, 高);
rt.anchoredPosition = new Vector2(0f, -20f);
```

#### ③ 顶部 + 横向拉伸（列表的一行）

```csharp
rt.anchorMin = new Vector2(0f, 1f);
rt.anchorMax = new Vector2(1f, 1f);
rt.pivot     = new Vector2(0.5f, 1f);
rt.sizeDelta = new Vector2(0f, 行高);      // ★ x=0 表示"和父级一样宽"
rt.anchoredPosition = new Vector2(0f, -y);
```

#### ④ 贴某一侧（行内的元素）

| 贴哪 | `anchorMin` = `anchorMax` | `pivot` | `anchoredPosition` |
|---|---|---|---|
| 左边 | `(0, 0.5)` | `(0, 0.5)` | `(左距, 0)` |
| 右边 | `(1, 0.5)` | `(1, 0.5)` | `(-右距, 0)` |
| 左上 | `(0, 1)` | `(0, 1)` | `(左距, -上距)` |

> **不变的规则**：`anchorMin == anchorMax` → 钉在一个点，`pivot` 决定元素往哪一边长。

### 什么时候用哪张牌（最实用的一张表）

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

### 把重复的锚点代码封起来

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


---

## 三、常见问题

| 现象 | 原因 |
|---|---|
| 改了 order 还是被盖住 | 两者不在同一个 Sorting Layer |
| UI 被 3D 物体挡住 | Canvas 用了 Screen Space - Camera，且相机 z 不对 |
| 粒子被裁掉 / 显示在 UI 下面 | 粒子的 Sorting Layer 没设对 |
| 角色武器和身体穿插 | 没用 Sorting Group 统一 |

---

---

## 待补

- [ ] Transform 的性能开销（`transform` 属性 vs `GetComponent<Transform>()`）
- [ ] 非等比缩放 + 旋转导致的斜切（Shear）
- [ ] `RectTransformUtility` 的常用方法（屏幕坐标 ↔ UI 坐标）
