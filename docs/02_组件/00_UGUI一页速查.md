# UGUI 一页速查

> 最后更新：2026-12-08
>
> 面试前最后 5 分钟看这个

---

<!-- 来源：知识库_Unity运行时UI速查.md L873-904 -->
# 二十、一页速查（打印贴墙上那种）

```
【UI 能显示的前提】
Canvas 存在 + 父级链能追到 Canvas + 元素 active + 颜色不是透明/黑

【点击能响的前提】
Canvas 上有 GraphicRaycaster + 场景里有 EventSystem

【RectTransform 四条】
锚点重合 → sizeDelta = 实际大小
锚点分开 → sizeDelta = 和父级的差值
pivot  → 元素往哪边长
anchoredPosition → 轴心离锚点多远

【四种锚点组合】
铺满    (0,0)→(1,1)     + offset 全 0
顶中    (0.5,1) 重合     pivot (0.5,1)
顶拉伸  (0,1)→(1,1)      pivot (0.5,1)  sizeDelta.x=0
贴侧    (x,0.5) 重合     pivot (x,0.5)

【刷新模式】
数量固定 → 场景建好 + 改文字
数量变化 → 代码建 + 倒序清空重建
启动时刷新一次 + 变化时再刷新（缺一不可）

【永远别忘】
父级要铺满全屏，否则 (0,1) 不是屏幕左上角
运行时文字只能 ASCII
清空永远倒序
订阅和广播的参数类型必须一致
```
