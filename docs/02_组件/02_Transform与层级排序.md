# Transform 与层级排序

> 最后更新：2026-12-08
>
> 通用 Transform（非 UI）与渲染层级。**排序问题是必考**：「两个物体谁盖谁」「为什么换了层级还不对」。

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

## 二、父子关系

```csharp
child.transform.SetParent(parent, false);   // false = 保持本地坐标
child.transform.SetParent(parent, true);    // true  = 保持世界坐标（位置会算成对应值）
```

**惯性思维陷阱**：`SetParent(p)` 不传第二个参数时默认 `true`，UI 里会出问题（缩放被拉、位置跑偏）。

---

## 三、渲染层级（谁盖谁）

**三层决定，从粗到细：**

| 层级 | 字段 | 说明 |
|---|---|---|
| ① **Sorting Layer** | `SpriteRenderer.sortingLayerName` | 层与层之间有固定顺序（在 Project Settings → Tags and Layers 里排） |
| ② **Order in Layer** | `SpriteRenderer.sortingOrder` | 同一层内的数字，**大的在上** |
| ③ **Hierarchy 顺序** | `transform.SetSiblingIndex()` | 同层级同 order 时，**越靠下越在上** |

### Canvas 的排序

- **Overlay 模式**：永远在所有 3D 物体之上
- **Screen Space - Camera / World Space**：参与正常渲染排序，用 `sortingLayerID` / `sortingOrder`
- 勾 `Override Sorting` 才能改 Canvas 的 sortingOrder

### Sorting Group

**一句话**：把一个子树当成**一个整体**参与排序。

**用途**：角色由多个 Sprite（身体+武器+特效）组成，要让整个角色作为一个单位排序，而不是每个 Sprite 单独排。

---

## 四、常见问题

| 现象 | 原因 |
|---|---|
| 改了 order 还是被盖住 | 两者不在同一个 Sorting Layer |
| UI 被 3D 物体挡住 | Canvas 用了 Screen Space - Camera，且相机 z 不对 |
| 粒子被裁掉 / 显示在 UI 下面 | 粒子的 Sorting Layer 没设对 |
| 角色武器和身体穿插 | 没用 Sorting Group 统一 |

---

## 待补

- [ ] Transform 的性能开销（`GetComponent<Transform>` vs `transform` 缓存）
- [ ] `RectTransform` 与 `Transform` 的继承关系（详见 `01_UGUI.md`）
