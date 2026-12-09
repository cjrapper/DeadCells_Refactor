# 物理：Collider 与 Rigidbody

> 最后更新：2026-12-08
>
> 2D 物理查询 / 碰撞判定 / 常见坑

---

<!-- 来源：知识库_Unity与实习合并.md L319-327 -->
## 2.3 物理与碰撞防坑
- **为什么硬核动作/平台游戏避免动态刚体做角色移动**：失控感。动态刚体由 PhysX 引擎管，带不可控的惯性、力、反弹，做不出"按键瞬间起、松手瞬间急停"的像素级精准手感
- **商业级解法**：
  - CharacterController：底层基于运动学（Kinematic），不受物理力影响，只能代码调 Move() 驱动，自带爬坡和防穿模
  - 手写 Kinematic 刚体：勾 Is Kinematic（AddForce 失效），纯靠射线（CapsuleCast/BoxCast）做碰撞侦测，代码直接改 Position，100% 控制权归程序员
- **易错难点**：误以为 Kinematic 可以被 AddForce 推动；或者不知道 Kinematic 物体能推开别人但别人推不动它

---



---

## 待补（这块是当前最薄的）

- [ ] `Collider2D` 家族：Box / Circle / Capsule / Composite / Tilemap
- [ ] `Rigidbody2D` 的 Body Type（Dynamic / Kinematic / Static）与什么时候用哪个
- [ ] `IsTrigger` vs 实体碰撞
- [ ] `Physics2D.OverlapCircle` / `Raycast` / `BoxCast` 的区别与层掩码
- [ ] 碰撞矩阵（Layer Collision Matrix）怎么配
- [ ] 连续碰撞检测（CCD）与高速穿透
- [ ] `OnCollisionEnter2D` vs `OnTriggerEnter2D` 的参数与触发条件
