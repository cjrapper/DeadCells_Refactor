# UGUI

> 上一篇：[Transform 与 RectTransform](01_Transform与RectTransform.md) · 下一篇：[UGUI 性能](03_UGUI性能与合批.md)

一个界面要能画出来，靠场景里的 Canvas 那一套。一个元素要能摆对，靠上一篇的锚点。这里只讲控件、布局和裁剪。

## 一、场景里的四件套

```
场景
├── Canvas
│   ├── CanvasScaler
│   ├── GraphicRaycaster
│   └── UI 元素
└── EventSystem
    └── StandaloneInputModule
```

| 组件 | 没有它 |
|---|---|
| Canvas | 不渲染 |
| CanvasScaler | 换分辨率就乱 |
| GraphicRaycaster | 点不到 |
| EventSystem | 所有点击都没反应。它不在 Canvas 下面，单独一个物体 |

按钮能看见但点了没反应，先看场景里有没有 `EventSystem`。

`CanvasScaler` 常用 Scale With Screen Size。Reference Resolution 填设计分辨率，Match 为 0 只跟宽度，1 只跟高度，0.5 折中。

Canvas 的渲染模式：

| 模式 | 相机 | 特点 |
|---|---|---|
| Screen Space - Overlay | 不需要 | 直接画到屏幕上，永远在最前 |
| Screen Space - Camera | 需要 | 画在指定相机前的平面上，能被 3D 挡住 |
| World Space | 需要 | Canvas 是场景里的物体。血条、名牌、VR |

谁盖住谁，先比不同 Canvas 的 Sorting Layer 和 Order in Layer，数字大的后画。同一个 Canvas 里，Hierarchy 越靠下越后画，越在上面。粒子被 UI 盖住或盖住角色，也是这条，见 [相机、音频与粒子](06_相机音频与粒子.md)。

## 二、代码里创建一个元素

`new GameObject("Bg")` 得到的是普通 `Transform`，而且挂在场景根上，不在 Canvas 下，所以看不见。UI 元素在创建时就要挂上 `RectTransform`，再 `SetParent(..., false)`。

```csharp
GameObject go = new GameObject("Bg", typeof(RectTransform), typeof(Image));
go.transform.SetParent(parent, false);
Image img = go.GetComponent<Image>();
img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
```

`Image` 不指定 sprite 也会画一块纯色。文字把 `Image` 换成 `TextMeshProUGUI`，按钮再加一个 `Button`，文字做成按钮的子物体。锚点用上一篇的四张牌，不在这里重写。`GameObject` 是类型，`gameObject` 是当前脚本所在的物体。`go.transform` 是变换组件，不是坐标。

项目里 `UIFactory` 包了 `CreatePanel`、`CreateText`、`CreateButton`。手写是为了知道上面这四步，之后用工厂。

## 三、布局

元素少、位置固定，用锚点。数量会变，父物体挂 Layout Group，子物体不用自己算坐标。背包格子用 `GridLayoutGroup`。

| 组件 | 排法 | 子物体尺寸 |
|---|---|---|
| `HorizontalLayoutGroup` / `VerticalLayoutGroup` | 一行或一列 | 参考子物体的 preferred size |
| `GridLayoutGroup` | 网格 | 由格子的 Cell Size 决定，不看子物体自己的尺寸 |

`LayoutElement` 挂在子物体上，声明 preferred / min。`ContentSizeFitter` 挂在容器上，高度可以跟着内容变。滚动列表的标准结构：

```
ScrollRect
└── Viewport（RectMask2D）
    └── Content（VerticalLayoutGroup + ContentSizeFitter）
```

Content 锚在顶部并横向拉伸，`pivot` 为 `(0.5, 1)`。列表裁剪用 `RectMask2D`，原因见下一节。

一行里面几个固定元素，不必按比例切父级。可以各自锚在左或右，写死边距；数量以后会加，就改用 Horizontal Layout Group。比例锚点（`anchorMin` 和 `anchorMax` 的 x 不一样）是「这一块要跟着父级拉宽」，不是「子元素会自动按比例排」。行容器只是一个共同的父级，子元素仍按自己的锚点摆。改行的 y，里面的东西一起动。

Layout Group 会触发布局重建。元素就两三个，手动摆更便宜。见 [UGUI 性能](03_UGUI性能与合批.md)。

## 四、Mask 和圆形头像

| | `Mask` | `RectMask2D` |
|---|---|---|
| 做法 | 模板测试。先把形状写入模板缓冲，子物体只画在模板值匹配的像素上 | CPU 算出矩形，shader 丢掉矩形外的像素 |
| 形状 | 任意，靠一张图 | 只能矩形 |
| 合批 | 打断 | 不打断 |

模板测试看的是模板缓冲里的整数，决定这个像素能不能画。深度测试看的是深度缓冲，决定谁在前面。不要把两者说成同一个测试。

方图要显示成圆头像：`RectMask2D` 做不到。美术直接出圆形图最简单，边缘容易锯齿。圆形 Image 加 `Mask`，子物体被裁进圆里，但多一次 DrawCall。自定义 shader 按 UV 到圆心的距离 `clip` 掉外面的像素，不打断合批，头像多的时候用这个。

## 五、刷新和看不见

数量永远是一个的（金币、血量），场景里放好文本，事件里只改 `text`。数量从 0 到 N 的列表，倒序 `Destroy` 子物体再按数据重造。倒序是因为删掉前面的，后面的下标会变。

开局要主动 `Refresh` 一次。只在 `OnEnable` 里订阅，没有人广播过的话，界面是空的，而且不报错。订阅的类型参数必须和 `Broadcast` 一致，见 [委托与事件](../02_CSharp/04_委托与事件.md)。

看不见时分成两类。根本没建出来：刷新有没有跑、开局有没有调用、事件名和签名对不对。建了但看不见：父物体是不是灰的、锚点有没有设、`sizeDelta` 是不是 0、文字是不是空的、alpha 是不是 0、是不是被 Hierarchy 更下面的元素盖住。

运行时若字体没有中文字形，中文会变成方块。`SetParent` 不写 `false`，位置和缩放会按世界坐标被拉一次。
