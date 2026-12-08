# Canvas 与 UI 基础

> 最后更新：2026-12-08
>
> Canvas 三模式 / CanvasScaler / GraphicRaycaster / EventSystem / 运行时构建

---

<!-- 来源：知识库_C#与Unity八股精讲.md L540-565 -->
## 4.1 Canvas 三种渲染模式 ★★★

### 一句话结论
**Overlay 直接渲染到屏幕、不经过相机，所以不需要相机 —— 跟 Sort Layer 无关。**

| 模式 | 渲染方式 | 需要相机吗 | 特点 |
|---|---|---|---|
| **Screen Space - Overlay** | 直接渲染到屏幕，**在所有内容最上层** | **不需要** | 永远不被遮挡；不受相机影响；随分辨率自动缩放 |
| **Screen Space - Camera** | 渲染到指定相机前方的一个平面上 | **需要** | 会被该相机前方的物体遮挡；可设 `Plane Distance` |
| **World Space** | Canvas 是场景里的普通 3D 物体 | **需要** | 可被遮挡、可缩放旋转；用于血条、名牌、VR UI |

### ⚠️ 高频错误
**"Overlay 排在最前面所以不需要相机"—— 错。**
Overlay 不是因为排序靠前，而是因为**它根本不走相机这条路**。这是因果搞反了。

### 规范回答：Overlay 为什么不需要相机？
> **因为 Overlay 模式的 Canvas 由 UI 系统直接渲染到屏幕缓冲区，不参与任何相机的视锥剔除和投影矩阵计算。**
>
> 换句话说，它不是"被相机看见"，而是"被直接贴到屏幕上"。所以场景里一个相机都没有，Overlay Canvas 照样显示。
>
> 另外两种模式必须指定相机，因为需要相机把 Canvas 从世界空间投影到屏幕空间。

**加分补充**：VR 里不能用 Overlay，因为 VR 需要双眼渲染和正确空间深度，Overlay 是平面贴图，会破坏立体感。

---


<!-- 来源：知识库_Unity运行时UI速查.md L10-119 -->
## 一、四件套（所有 UI 元素都是这四步）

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

## 1.5 那四行代码里每个符号到底是什么（初学者最容易糊的地方）

### `new GameObject("名字", typeof(RectTransform), typeof(Image))`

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

### `GameObject` vs `gameObject`

| 写法 | 是什么 |
|---|---|
| `GameObject`（大写 G） | **类型**（类名） |
| `gameObject`（小写 g） | **MonoBehaviour 的属性**，指向"**这个脚本挂的那个物体**" |

> `gameObject` 只是"脚本自己所在的位置"。
> **不代表"在它里面创建的物体会自动成为子物体"** —— 那个要自己 `SetParent`。

### `go.transform` 不是"获取位置"

```
go.transform          → 拿到 Transform 组件
go.transform.position → 才是位置
```

**Transform 管三样**：位置、旋转、缩放。

### `SetParent(parent, false)` 里的 `parent` 是谁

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

### `GetComponent<RectTransform>()` 为什么还要"获取"

**要改一个组件的属性，必须先拿到它的引用。**

`new GameObject(...)` 返回的是 **`GameObject`（容器）**，不是组件。所以要 `GetComponent` 才能拿到组件对象。

```csharp
RectTransform rt = go.GetComponent<RectTransform>();   // 先在 go 上找到它
rt.anchorMin = ...;                                     // 才能改它
```

### 小结：五个符号的关系

```
go                  → 一个 GameObject（场景里的"容器"）
go.transform        → 它的 Transform / RectTransform 组件
go.GetComponent<T>() → 拿到它身上某个组件
gameObject          → 当前脚本所在的 GameObject
transform           → 当前脚本所在物体的 Transform
```

---


<!-- 来源：知识库_Unity运行时UI速查.md L435-503 -->
# 十二、UGUI 的整体结构：一个 UI 要能显示，需要什么东西

## 12.1 四件套（缺一不可）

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

## 12.2 CanvasScaler 的两种常用模式

| 模式 | 效果 | 什么时候用 |
|---|---|---|
| **Constant Pixel Size** | UI 大小固定像素 | 只在一种分辨率上跑 |
| **Scale With Screen Size** | 按参考分辨率等比缩放 | **绝大多数游戏用这个** |

**选 Scale With Screen Size 时两个关键参数：**
- **Reference Resolution**：设计稿分辨率（比如 1920×1080）
- **Match**：0 = 只按宽度缩放，1 = 只按高度缩放，0.5 = 折中

> 你的项目现在用哪种，**去场景里点开 Canvas 看一眼**。

## 12.3 Canvas 三种渲染模式

| 模式 | 渲染方式 | 需要相机 | 特点 |
|---|---|---|---|
| **Screen Space - Overlay** | 直接画到屏幕，**永远最上层** | **不需要** | 不受任何相机影响，最简单 |
| **Screen Space - Camera** | 画到指定相机前方的一个平面 | **需要** | 会被 3D 物体遮挡；可设 `Plane Distance` |
| **World Space** | Canvas 变成场景里的 3D 物体 | **需要** | 可被遮挡 / 缩放 / 旋转；VR、血条、名牌用 |

> **Overlay 为什么不需要相机**：它由 UI 系统**直接画到屏幕缓冲**，不经过任何相机的视锥和投影。
> 换句话说，它不是"被相机看见"，是"直接贴到屏幕上"。

## 12.4 渲染顺序（谁盖谁）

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

---

