# DINOv2（Meta）—— 插件 `model.dinov2`

**功能：** 在本机本地运行 **DINOv2** 模型家族（Meta）。它是图像编码器：对项目中的一张图片或一个图片文件夹计算
**特征向量**以及图片之间的**相似度矩阵**。它不是生成器，不会画图，但能告诉你哪些画面相似、把它们分组，并把画面与参考图比对
（例如检查视频角色有没有「走样」）。

模型：https://huggingface.co/facebook/dinov2-base（以及同系列的 `-small`、`-large`、`-giant`）
源码：https://github.com/facebookresearch/dinov2

---

## 家族中的四个模型

插件有四个动作，每个模型一个。每个都可以单独做成一个「自动软件」执行者。

| 动作（工具） | HuggingFace 模型 | 参数量 | 向量维度 | 权重 | 运行设备 |
|---|---|---|---|---|---|
| `dinov2_small_embed` | `facebook/dinov2-small`（ViT-S/14） | 2100 万 | 384 | 约 88 MB | CPU 或显卡 |
| `dinov2_base_embed` | `facebook/dinov2-base`（ViT-B/14） | 8600 万 | 768 | 约 346 MB | CPU 或显卡 |
| `dinov2_large_embed` | `facebook/dinov2-large`（ViT-L/14） | 3 亿 | 1024 | 约 1.2 GB | 建议显卡 |
| `dinov2_giant_embed` | `facebook/dinov2-giant`（ViT-g/14） | 11 亿 | 1536 | 约 4.5 GB | 8 GB 以上显存 |

权重在模型**首次调用时自动下载**到本机的 HuggingFace 缓存，之后运行无需联网。巨型模型标记为「单实例」：系统不会同时启动两个，第二个任务会等待。

---

## 程序

需要**带 torch 和 transformers 的 Python**。插件行中的**「安装」**按钮（**设置 → 插件与 MCP**）会安装我们的
`dinov2-python` 包：下载 Python 3.12，并在其中装好 torch（CUDA 12.4）、transformers 和 Pillow（约 3 GB，耗时 10–30 分钟）。
使用独立 Python 是有意为之：系统 Python 通常没有 torch，因此不在 `PATH` 中查找。

如果你已经有装好这些库的环境（包括没有该包的 Linux 和 macOS），请在路径字段中填写它的 `python`。

---

## 如何布置任务

1. 新建一个**「自动软件」**执行者，插件 `model.dinov2`，操作选所需模型。
2. 在任务描述中用 `in:` 行指定要处理的内容 —— **相对于项目文件夹**的路径，文件或文件夹（包括子文件夹；png、jpg、jpeg、webp、bmp、tif）：

   ```
   in: frames/scene1
   ```

3. 可选 —— `device:` 行：`auto`、`cuda` 或 `cpu`。

结果是任务产物中的 `J-N-dinov2-<模型>.json`，旁边是输出日志 `J-N-console.log`。

## 结果文件内容

| 字段 | 含义 |
|---|---|
| `model`、`device`、`dim` | 模型、设备、向量维度 |
| `files` | 按顺序列出处理过的图片 |
| `cosine` | CLS 向量的余弦相似度矩阵：取值 −1 到 1，越接近 1 越相似 |
| `images[].cls` | 图片的 CLS 向量 —— 用于比较的全局特征 |
| `images[].patchMean` | patch 向量的均值 —— 另一种全局特征 |

---

## 许可

| | |
|---|---|
| 模型权重 | **Apache-2.0** —— 四个模型均是（https://huggingface.co/facebook/dinov2-base，`license` 字段；核对于 2026-12-17） |
| 商业使用 | 允许 |
| 生成费用 | **无** —— 由你的电脑计算 |
| 调用代码 | 自有（在插件清单中）；库 torch（BSD-3）与 transformers（Apache-2.0） |

---

## 错误

* **「DINOv2: no input」** —— 任务描述中没有 `in:` 行。
* **「DINOv2: no images in …」** —— 文件夹中没有受支持格式的图片。
* **ModuleNotFoundError: torch / transformers** —— 路径指向的 Python 没有这些库；点击「安装」或指定其他环境。
* **CUDA out of memory** —— 显存不足：换更小的模型或设置 `device: cpu`。
* **首次调用时无法访问 huggingface.co** —— 权重尚未下载；需要联网（或在 `HTTPS_PROXY` 中设置代理）。
