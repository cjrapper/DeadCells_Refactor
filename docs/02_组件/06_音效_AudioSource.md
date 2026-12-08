# 音效 AudioSource

> 最后更新：2026-12-08
>
> 常考：「2D/3D 音效区别」「怎么播一次性音效」「为什么没声音」。

---

## 一、AudioSource vs AudioListener

| | 数量 | 作用 |
|---|---|---|
| **AudioSource** | 可以很多个 | **发声源** |
| **AudioListener** | **场景里只能有一个** | 耳朵（通常挂在主相机上） |

> **两个 Listener 会报警告**，声音行为异常 —— 这是最常见的"没声音"原因之一。

## 二、常见的几个属性

| 属性 | 说明 |
|---|---|
| `clip` | 音频片段 |
| `playOnAwake` | 物体启用时自动播 |
| `loop` | 循环 |
| `volume` / `pitch` | 音量 / 音高（**pitch 随机化可以让重复音效不呆板**） |
| `spatialBlend` | 0 = 2D（UI/背景乐），1 = 3D（世界音效） |
| `minDistance` / `maxDistance` | 3D 音效的衰减范围 |

## 三、播一次性音效

```csharp
audioSource.PlayOneShot(clip, volume);
```

**为什么要 `PlayOneShot` 而不是改 `clip` 再 `Play()`**：`PlayOneShot` 可以**同时叠多个音**，改 `clip` 会打断上一个。

**注意**：`PlayOneShot` 的音量是**乘在 `audioSource.volume` 之上**的。

## 四、常见问题

| 现象 | 原因 |
|---|---|
| 完全没声音 | 没有 AudioListener / 相机被禁用了 Listener |
| 打击音效听着重复 | 没做 `pitch` 随机 |
| 音效被截断 | 对象池回收太快，AudioSource 被销毁 |
| 3D 音效没空间感 | `spatialBlend` 还是 0 |

## 待补

- [ ] AudioMixer 分组与音量控制
- [ ] 音效对象池（频繁播放时的做法）
- [ ] 音频压缩格式（PCM / ADPCM / Vorbis）与内存
- [ ] 打击感的音效设计原则（层叠、随机化、延迟）
