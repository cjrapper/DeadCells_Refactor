# Transform 与 RectTransform

> 上一篇：[打包与热更新](../03_Unity引擎/04_打包与热更新.md) · 下一篇：[UGUI](02_UGUI.md)

`RectTransform` 继承 `Transform`。世界坐标和父子关系在前半，锚点在后半。Canvas 的 Sorting Layer 不在这里，见 [UGUI](02_UGUI.md)。

## 一、Transform

| 属性 | 含义 |
|---|---|
| `position` / `localPosition` | 世界坐标 / 相对父物体 |
| `rotation` / `localRotation` | 同上 |
| `lossyScale` / `localScale` | 世界缩放（含父级）/ 局部缩放 |

三个坑：改完 `position` 再换父物体，世界坐标要保持，局部坐标会被重算。子物体的实际大小看 `lossyScale`，父级缩放会叠上来。父级非等比缩放再旋转，会产生斜切，Inspector 里不明显，碰撞体会歪。

```csharp
child.SetParent(parent, false);   // 保持本地坐标。UI 用这个
child.SetParent(parent, true);    // 保持世界坐标
```

`SetParent(parent)` 不写第二个参数时默认是 `true`。UI 上会把缩放和位置按世界坐标重算，元素跑偏。

## 二、三个位置

- `position`：世界坐标。UI 里基本不用。
- `localPosition`：相对父物体。
- `anchoredPosition`：相对锚点。布局用这个。

锚点重合时，`sizeDelta` 是宽高。锚点分开时，`sizeDelta` 是和父级的差，0 表示跟父级一样大。大小不对时，先看锚点是钉在一个点上，还是被拉开了。

## 三、锚点重合还是分开

重合像一张便签，一颗图钉钉在父级的一个点上。父级变大，便签跟着那个点挪，尺寸不变。分开像一块橡皮布，角被钉在父级的不同位置上。父级变大，元素被拉开。

父级 600×400。

左上角一个固定小框（重合）：

```csharp
anchorMin = anchorMax = (0, 1);
pivot = (0, 1);
sizeDelta = (200, 100);
anchoredPosition = (10, -20);
```

宽 200、高 100。元素左上角在父级左上角往右 10、往下 20。

四边留白的全屏框（分开）：

```csharp
anchorMin = (0, 0);
anchorMax = (1, 1);
offsetMin = (10, 20);     // 左下角离父级左下
offsetMax = (-10, -20);   // 右上角离父级右上
```

宽 580、高 360。这时 `sizeDelta` 显示成 `(-20, -40)`，就是和父级的差，不是元素的宽高。

## 四、四张常用牌

先问尺寸要不要跟着父级变。要，就拉开锚点。不要，就把 `anchorMin` 和 `anchorMax` 设成同一个点，再用 `pivot` 决定往哪边长。

| 场景 | 锚点 | 尺寸怎么写 |
|---|---|---|
| 背景、遮罩，铺满父级 | `(0,0)` 到 `(1,1)` | `offsetMin` 和 `offsetMax` 都是 0 |
| 标题，顶上居中，大小固定 | 重合在 `(0.5, 1)`，`pivot` 也是 `(0.5, 1)` | `sizeDelta` 是宽高，`anchoredPosition` 是 `(0, -20)` 这种 |
| 列表的一行，宽跟父级、高固定 | 左边 `(0, 1)`，右边 `(1, 1)`，`pivot` `(0.5, 1)` | `sizeDelta` 的 x 为 0，y 为行高 |
| 行内贴左或贴右 | 重合。左：`(0, 0.5)`；右：`(1, 0.5)` | `sizeDelta` 是宽高，`anchoredPosition` 的 x 是边距 |

UGUI 里什么时候改用 Layout Group，见 [UGUI](02_UGUI.md)。不要在那边再写一套锚点数字。
