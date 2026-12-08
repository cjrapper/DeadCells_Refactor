# 相机 Camera

> 最后更新：2026-12-08
>
> 常考：「正交 vs 透视」「相机跟随怎么做」「为什么 UI 没显示」。

---

## 一、Projection 两种模式

| | Perspective（透视） | Orthographic（正交） |
|---|---|---|
| 效果 | 近大远小 | 无透视，2D 常用 |
| 关键参数 | `Field of View` | **`orthographicSize`** = 视野高度的一半 |
| 用途 | 3D | **2D 游戏** |

> **2D 里 `orthographicSize = 5`** 表示屏幕高度对应 10 个世界单位（上下各 5）。

## 二、Camera 的重要属性

| 属性 | 作用 |
|---|---|
| `clearFlags` | 清屏方式（Skybox / Solid Color / Depth only） |
| `cullingMask` | 只渲染哪些 Layer（**做小地图/分层渲染就用它**） |
| `depth` | 多个相机时的渲染顺序，**大的后渲染 = 在上层** |
| `orthographic` | 是否正交 |
| `targetTexture` | 渲染到贴图（小地图、UI 相机烘焙） |

## 三、2D 相机跟随

**三种做法：**

1. **直接挂脚本**：`transform.position = target.position + offset`（简单，会抖）
2. **`SmoothDamp` 平滑**：`Vector3.SmoothDamp`，带惯性
3. **Cinemachine**：Unity 官方插件，带死区、跟随、边界限制

> 2D 项目里，**相机要跟着角色但背景要慢一点（视差）** —— 用不同的 `z` 或者比例系数。

## 四、常见问题

| 现象 | 原因 |
|---|---|
| UI 不显示 | Canvas 是 Screen Space - Camera，但相机没指对/没渲染 UI 层 |
| 2D 物体看不到 | 相机是 Perspective 且 z 不对，或 `orthographicSize` 太小 |
| 画面有拖影 | `clearFlags` 设成了 Don't Clear |
| 相机跟随时抖动 | 在 `Update` 里跟随但角色在 `FixedUpdate` 里移动 → **改到 `LateUpdate`** |

## 待补

- [ ] 视差滚动（Parallax）的实现与系数
- [ ] 相机边界限制（Clamp / Confiner）
- [ ] Screen Shake 的实现（叠加在跟随之上）
- [ ] 多相机分层（UI / 小地图 / 主场景）
