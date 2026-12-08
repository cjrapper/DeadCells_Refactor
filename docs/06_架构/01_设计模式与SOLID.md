# 设计模式与 SOLID

> 最后更新：2026-12-08
>
> SOLID / 里氏替换 / 单例 / 观察者 / 工厂 / 状态 / 组合 / 享元

---

<!-- 来源：知识库_C#与Unity八股精讲.md L483-535 -->
# 三、设计模式

## 3.1 SOLID 五大原则 ★★

### 一句话结论
**记忆口诀：单 开 里 接 依。**

| 字母 | 原则 | 一句话定义 |
|---|---|---|
| **S** | 单一职责 SRP | 一个类**只有一个引起它变化的原因**，只负责一件事 |
| **O** | 开闭原则 OCP | **对扩展开放，对修改关闭** —— 加功能靠加新代码，不改老代码 |
| **L** | 里氏替换 LSP | **子类必须能替换父类**而不破坏程序正确性 |
| **I** | 接口隔离 ISP | 不强迫类实现它**用不到**的方法；多个专用接口优于一个臃肿大接口 |
| **D** | 依赖倒置 DIP | **高层模块不依赖低层模块，都依赖抽象** |

### 开闭原则的标准表述
> "软件实体（类、模块、函数）应该**对扩展开放、对修改关闭**。实现手段是**抽象 + 多态**：把变化点抽成接口或虚方法，新增行为时写新实现，不动调用方。"

### 项目对应（你的四种扩展机制正好是 OCP 的四种落地）
| 机制 | 什么时候用 |
|---|---|
| **枚举** | 种类固定、需要代码分支（`SfxId`、`ShopItemType`） |
| **ScriptableObject** | 数据会持续增长、要策划配（`WeaponData`、`ShopData`、`LootTable`） |
| **接口** | 能力契约，不相关的类都要实现（`IDamageable`、`ISaveable`） |
| **继承 + 虚方法** | 同一家族共享大量逻辑（`Enemy` → `SlimeEnemy` / `FlyingEnemy`） |

---

## 3.2 里氏替换原则的实际应用 ★★

### 一句话结论
**子类可以替换父类，且不破坏程序的正确性。落地成两条硬规则：前置条件不能加强，后置条件不能削弱。**

### 两条硬规则
- **前置条件不能加强**：子类不能比父类要求更多（不能缩小参数范围、不能要求父类没要求的状态）
- **后置条件不能削弱**：子类不能比父类承诺更少（不能少做事、不能返回父类不会返回的结果）

### 经典反例：正方形继承长方形
长方形有"设宽不影响高"的约定；正方形设宽会连带改高，**破坏了这个约定**。于是任何"把正方形当长方形用"的代码都会出错 —— 继承在语法上成立，在**语义**上不成立。

**另一个常见违反**：子类抛出父类没有声明的异常。

**正确做法**：用**组合**或**接口**代替不合适的继承。

> ⚠️ **易错**：里氏替换**不是**在问工厂模式。工厂方法属于**开闭原则 / 依赖倒置**的范畴。

### 项目对应（这题你有真实案例，一定要用）
- **正例**：`Enemy.MoveHorizontal` 是虚方法，`SlimeEnemy` 覆写成"跳着走"。但它仍然满足基类约定 —— **"沿水平方向移动"**，只是实现方式不同。**这就是合法的里氏替换。**
- **另一个正例**：`IDamageable` 让玩家和敌人共用同一套伤害逻辑。
- **可以主动说的坑**：我曾把同一个伤害判定复制到多个状态类里，导致修了一处漏了另一处。**从设计原则看，这违反了 DRY，正确做法是抽成公共方法。**

---


<!-- 来源：知识库_Unity与实习合并.md L182-289 -->
## 1.5 设计模式专题（常考模式一个模块）

> 面试原则：**每个模式都要配"我项目里用在哪"**，纯背定义是送死。

### 1.5.1 单例模式（Singleton）
```csharp
// 饿汉式（最简单，推荐）：static readonly 在类加载时就创建，天然线程安全
public class AudioManager
{
    public static readonly AudioManager Instance = new AudioManager();
    private AudioManager() { }          // 私有构造，外部不能 new
}

// 懒汉式（用到才创建）：多线程环境必须加锁
public class ConfigManager
{
    private static ConfigManager instance;
    private static readonly object locker = new object();

    public static ConfigManager Instance
    {
        get
        {
            if (instance == null)              // 第一次检查：避免每次都加锁（性能）
            {
                lock (locker)                  // 加锁：防止多线程同时创建
                {
                    if (instance == null)      // 第二次检查：防止锁内重复创建
                        instance = new ConfigManager();
                }
            }
            return instance;
        }
    }
    private ConfigManager() { }
}
// volatile 的作用：防止 CPU 指令重排——"分配内存→初始化→赋值"三步可能被重排成
// "分配内存→赋值→初始化"，另一个线程可能拿到未初始化的实例（双重检查锁的标准配套）

// Unity Mono 单例（你项目的写法）：挂 GameObject 上，Awake 判空
public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }
    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }
}
// 注意：Unity 的生命周期函数只在主线程执行，所以 Mono 单例不需要 lock；
// 但场景里只能有一个，重复挂载要 Destroy 自己
```
- **作用**：保证一个类只有一个实例 + 全局访问点；私有构造函数防止外部 new
- **优缺点**：
  - 优点：全局唯一、访问方便、省去传引用
  - 缺点：隐藏依赖（谁都在用，测试困难）、生命周期难控制（全局单例常驻内存）、滥用变成"全局变量"、场景切换要手动清理
  - 面试加分：**"单例的缺点我知道，所以只对真正全局唯一的系统用单例（对象池/事件中心/配置），业务模块尽量依赖注入或事件解耦"** —— 你项目里 EventCenter 就是刻意用单例 + 其余模块走事件

### 1.5.2 观察者模式（Observer）→ 你的 EventCenter
- 定义：一个对象状态变化，通知所有订阅者，订阅者与发布者互不认识
- 你的例子：PlayerHealth 广播 PlayerHurt → PlayerLuaBridge 订阅切 ABNORMAL 层；UI 订阅血量变化
- 传统观察者 vs 事件中心：传统要拿引用（player.OnDead += UpdateUI，弱耦合）；事件中心零耦合（全靠事件名匹配）

### 1.5.3 工厂模式（Factory）→ 你的武器/敌人创建
```csharp
// 简单工厂：根据类型创建对象，调用方不关心具体类
public static class WeaponFactory
{
    public static WeaponData Create(WeaponType type)
    {
        return type switch
        {
            WeaponType.Sword => Resources.Load<SwordWeapon>("Weapons/IronSword"),
            WeaponType.Ranged => Resources.Load<RangedWeapon>("Weapons/FireballData"),
            _ => null,
        };
    }
}
```
- 解决什么：把"创建谁"从业务代码里剥离，新增武器类型只改工厂，调用方零改动（开闭原则）
- 你项目里还能讲：状态工厂（Lua 状态工厂函数，每只敌人独立实例）

### 1.5.4 状态模式（State）→ 你的 FSM
- 定义：把"每个状态的行为"封装成独立类，状态切换 = 换对象，去掉 if-else 面条
- 你的例子：HFSM 三层（BASE/ACTIVE/ABNORMAL）+ 状态工厂
- 关联考点：开闭原则（加状态不改老状态代码）、单一职责、和"枚举+switch"的对比

### 1.5.5 组合模式（Composite）→ 你的行为树
- 定义：树形结构，叶子（Action/Condition）和组合（Sequence/Selector）统一接口，递归调用
- 你的例子：BehaviourNode 抽象基类，SequenceNode/SelectorNode 持有子节点列表，Tick() 递归

### 1.5.6 享元模式（Flyweight）→ 你的对象池
- 定义：共享细粒度对象避免重复创建（对象的"内部状态"共享，"外部状态"分离）
- 你的例子：对象池复用高频对象（残影/弹丸/粒子）；也可以讲图集（共享一张大纹理）

### 1.5.7 MVC / MVP / MVVM（架构级，了解即可）
- **MVC**：Model（数据）+ View（显示）+ Controller（输入/逻辑）。用户操作 → Controller → 改 Model → 通知 View 刷新
- **MVP**：View 和 Model 不直接通信，全走 Presenter（测试友好）
- **MVVM**：View 和 ViewModel 双向绑定（数据变化自动刷 UI），Unity 里常配 UI Toolkit / UniRx / MVVM 框架
- **Unity 里的"轻量 MVC"**：你的项目就是——Model（SaveData/WeaponData/血量数据）+ View（UIManager/血条）+ Controller（PlayerController）+ 事件总线解耦。面试可以这么讲："我的项目是轻量 MVC 变体：数据在组件里，UI 只订阅事件，控制器负责状态机调度，没有直接 View↔Model 引用"

### 1.5.8 其他高频
- **命令模式**：把操作封装成对象（支持撤销/重做、输入队列）——游戏里实现回放/操作序列
- **装饰器模式**：动态给对象加职责（行为树 Decorator 节点、Buff 系统）
- **中介者模式**：对象间不直接通信，走中介（EventCenter 就是中介者/观察者混合体）

---

