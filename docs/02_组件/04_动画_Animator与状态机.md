# 动画：Animator 与动画状态机

> 最后更新：2026-12-08
>
> 面试常考：「Animator 和 Animation 的区别」「状态机怎么切」「为什么动画卡在某一帧」。

---

## 一、Animation vs Animator

| | Animation | Animator |
|---|---|---|
| 是什么 | 单个动画片段 + 播放器 | **状态机**，管理多个片段的切换 |
| 什么时候用 | 简单播一段（开门、UI 动效） | 角色（待机/走/跑/攻击/受击） |
| 依赖 | 不需要 Controller | 需要 AnimatorController |

## 二、Animator 的关键设置

| 设置 | 说明 |
|---|---|
| `Update Mode` | Normal（跟 Update）/ Animate Physics（跟 FixedUpdate）/ Unscaled Time |
| `Culling Mode` | 什么时候停止更新（Always Animate / Cull Update Transforms / Cull Completely） |
| `Apply Root Motion` | 动画是否驱动位移（**动作游戏通常关掉，用代码控位移**） |

## 三、参数与过渡

- **参数类型**：Float / Int / Bool / **Trigger**
- **Trigger 的坑**：是"一次性"的，触发后自动复位；**如果同帧设两次会丢一次**
- **过渡（Transition）**：可以设 `Has Exit Time`（等当前动画播完）或 `过渡时长`

## 四、常见问题

| 现象 | 原因 |
|---|---|
| 动画卡在第一帧 | Clip 的 `Loop Time` 没勾，或 State 没连 Exit |
| 切换有延迟 | 过渡时长设太长 / 有 Exit Time |
| 状态机不进下一个状态 | 参数没设 / 条件写成 AND 了但只满足一个 |
| 动画播了但角色不动 | `Apply Root Motion` 开着但 Clip 没位移曲线 |

## 待补

- [ ] Avatar 与骨骼 / Humanoid vs Generic
- [ ] 动画事件（Animation Event）与代码联动
- [ ] Blend Tree（1D/2D）怎么配
- [ ] Animator 的性能开销与优化（分层、`animator.updateMode`）
