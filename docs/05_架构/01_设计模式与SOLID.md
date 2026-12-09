# 设计模式与 SOLID

> 上一篇：[相机、音频与粒子](../04_组件/06_相机音频与粒子.md) · 下一篇：[扩展手段与分层](02_扩展手段与分层.md)

原则记五条。这组笔记里真正要能写出来的例子是单例。观察者的代码在 [委托与事件](../02_CSharp/04_委托与事件.md)，不在这里再贴一遍。

## 一、SOLID

| 字母 | 原则 | 一句话 |
|---|---|---|
| S | 单一职责 | 一个类只有一个会让它改动的原因 |
| O | 开闭 | 加功能靠新代码，不改旧的调用方。做法是抽象加重写 |
| L | 里氏替换 | 子类换到父类的位置上，原有约定还成立 |
| I | 接口隔离 | 不要强迫类实现用不到的方法 |
| D | 依赖倒置 | 高层和低层都依赖抽象，高层不直接依赖具体类 |

里氏替换看的是约定，不是语法上能不能继承。正方形继承长方形，改宽会把高一起改掉，就破坏了「改宽不影响高」。工厂不是这个原则，它落在开闭和依赖倒置上。

开闭在项目里对应四种做法：枚举、ScriptableObject、接口、虚方法。什么时候用哪个，见 [扩展手段与分层](02_扩展手段与分层.md)。

## 二、单例

保证一个类只有一个实例，并给一个全局入口。构造函数私有，外面不能 `new`。

饿汉式在类型初始化时就建好，由运行时保证只建一次。这是纯 C# 类，不挂在物体上：

```csharp
public class AppSettings
{
    public static readonly AppSettings Instance = new AppSettings();
    private AppSettings() { }
}
```

懒汉式第一次用到才建。多线程下要锁，并且锁里面再判断一次。`volatile` 防止指令重排：分配内存、调用构造、把引用写出去这三步若被重排，别的线程可能拿到还没构造完的对象。

```csharp
public class ConfigManager
{
    static volatile ConfigManager instance;
    static readonly object locker = new object();

    public static ConfigManager Instance
    {
        get
        {
            if (instance == null)
            {
                lock (locker)
                {
                    if (instance == null)
                        instance = new ConfigManager();
                }
            }
            return instance;
        }
    }

    ConfigManager() { }
}
```

Unity 的生命周期在主线程上跑，Mono 单例不用这把锁。场景里挂两份就销毁后挂的那份。`ShopPanel` 是这一种：

```csharp
public static ShopPanel Instance { get; private set; }

void Awake()
{
    if (Instance != null) { Destroy(gameObject); return; }
    Instance = this;
}
```

`EventCenter` 和项目里的 `AudioManager` 同样在 `Awake` 里登记，并且 `DontDestroyOnLoad`（或挂在已经 DontDestroyOnLoad 的物体上），因为切场景后还要能用。静态引用是什么，见 [实例与引用](../02_CSharp/03_实例与引用.md)。

缺点：谁都能拿，依赖看不出来，测试互相污染，生命周期比场景长，卸场景后可能还指着已销毁的物体。只给真正全局的系统用，比如事件中心和对象池。业务模块优先用事件，而不是再加一个单例。

## 三、其余模式只记项目里的那一句

观察者：一个对象变化，通知所有订阅者，双方不必互相持有。直接 `player.OnHurt += UpdateUI` 仍然要拿着 `player`。`EventCenter` 按事件名匹配，调用方可以不认识 UI。泛型是为了不装箱，代码见 [委托与事件](../02_CSharp/04_委托与事件.md)。

工厂：`PlayerCombat` 按名字 `Resources.Load<WeaponData>`，拿到的是 `SwordWeapon` 或 `RangedWeapon` 资产，调用方只调 `Attack`。新增一种武器是加一个 `WeaponData` 子类，不改战斗里的调用。

状态：`EnemyStateMachine.ChangeState` 先 `Exit` 再换对象再 `Enter`，每个状态自己的行为在子类里，不在状态机里写一长串 `if`。

享元：重复出现的弹丸、残影不每次 `Instantiate`。`SamplePool` 复用同一批实例，见 [资源与内存](../03_Unity引擎/03_资源与内存.md)。

命令把一次操作收成对象，用来做回放和撤销。装饰器在原对象外再包一层行为，Buff 是这个形状。中介者让模块不直接互相引用，事件中心同时有观察者和中介者的味道，机制仍以上面那一节为准。

这个项目可以讲成轻量的 MVC：数据在 `WeaponData`、存档和角色状态里，UI 负责显示，`PlayerController` 和状态机负责输入和切换，模块之间用事件，而不是 UI 直接改战斗。
