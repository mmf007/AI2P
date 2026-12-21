# DINOv2（Meta）—— 插件 `model.dinov2`

**功能：** 在本机本地运行 **DINOv2** 模型家族（Meta）。它是图像编码器：对项目中的一张图片或一个图片文件夹计算
**特征向量**以及图片之间的**相似度矩阵**。它不是生成器，不会画图，但能告诉你哪些画面相似、把它们分组，并把画面与参考图比对
（例如检查视频角色有没有「走样」）。

模型：https://huggingface.co/facebook/dinov2-base（以及同系列的 `-small`、`-large`、`-giant`）
源码：https://github.com/facebookresearch/dinov2

---

## 家族中的四个模型

插件有四个操作，每个模型一个。每个模型在**模型目录中都有一条记录**，显示权重大小和「安装」按钮。

| 模型目录记录 | 操作（工具） | HuggingFace 模型 | 参数量 | 向量 | 权重 `model.safetensors` | 在哪里计算 |
|---|---|---|---|---|---|---|
| `DINOv2-ViT-S-14` | `dinov2_small_embed` | `facebook/dinov2-small`（ViT-S/14） | 2100 万 | 384 | 88,249,960 字节（约 84 MiB） | CPU 或显卡 |
| `DINOv2-ViT-B-14` | `dinov2_base_embed` | `facebook/dinov2-base`（ViT-B/14） | 8600 万 | 768 | 346,345,912 字节（约 330 MiB） | CPU 或显卡 |
| `DINOv2-ViT-L-14` | `dinov2_large_embed` | `facebook/dinov2-large`（ViT-L/14） | 3 亿 | 1024 | 1,217,522,888 字节（约 1.13 GiB） | 建议显卡 |
| `DINOv2-ViT-g-14` | `dinov2_giant_embed` | `facebook/dinov2-giant`（ViT-g/14） | 11 亿 | 1536 | 4,546,005,432 字节（约 4.23 GiB） | 8 GB 及以上显存的显卡 |

巨型模型标记为「单实例」：两个这样的任务不会同时启动，第二个任务会等待。

---

## 在哪里选择模型，权重放在哪里

**选择并安装模型：** **设置 → 模型 → DINOv2-ViT-S-14**（或其余三个之一）→ **「安装」**。该按钮会安装：

* 权重 `config.json`、`preprocessor_config.json`、`model.safetensors`，放入**服务器设置中的模型目录**：
  `<模型仓库>/models/dinov2/<变体>`，变体为 `small`、`base`、`large` 或 `giant`；
* `dinov2-python` 包（见下文「程序」），如果尚未安装。

模型目录即本服务器表单（**设置 → 服务器**，config.json 中的 `storage.modelsRepo`）中的**「模型仓库」**字段。
如果 C 盘快满了，把这个目录放到其他磁盘（例如 M:），DINOv2 的权重也会放到那里。

**程序从不联网。** 调用只从该目录读取权重（`HF_HUB_OFFLINE=1`、`local_files_only`），`HF_HOME` 和 `TORCH_HOME`
被移到权重旁边（`<仓库>/models/dinov2/.hf-home`、`.torch`）。用户的 HuggingFace 缓存
（`%USERPROFILE%\.cache\huggingface`）中不会写入任何内容。模型未安装时，操作会**在启动前拒绝**：
「模型「DINOv2-ViT-S-14」未安装……请安装模型」。不会静默下载。

> 如果您调用过插件第 1 版（1.223 版本），权重可能已经在
> `%USERPROFILE%\.cache\huggingface\hub\models--facebook--dinov2-*` 中。第 2 版插件不会读取它们，
> 可以删除这些文件夹以释放 C 盘空间。

---

## 程序

需要**带 torch 和 transformers 的 Python**。模型记录的同一个「安装」按钮会安装它，插件行中的**「安装」**按钮
（**设置 → 插件与 MCP**）也可以：`dinov2-python` 包——下载 Python 3.12 构建并在其中安装 torch（CUDA 12.4）、
transformers 和 Pillow，约 3 GB，需要 10–30 分钟。之所以单独使用 Python，是因为系统 Python 通常没有 torch，
所以不在 `PATH` 中查找程序。

该包安装到服务器设置中的**软件包安装目录**（为空时为 `<模型仓库>/packages`）。安装期间 pip 缓存（`PIP_CACHE_DIR`）、
`TORCH_HOME`、`HF_HOME` 和临时目录（`TMP`/`TEMP`）也被移到 `<包目录>/.cache`：带 CUDA 的 torch wheel 有好几 GB，
默认情况下 pip 会把它们留在 C 盘。安装完成后可以清空 `.cache` 文件夹。

如果您已经有装好这些库的环境（包括没有该包的 Linux 和 macOS），请在路径字段中填写其 `python`（`python.exe`）。

---

## 如何把任务交给所需的模型

1. 安装模型（见上文）：**设置 → 模型 → DINOv2-ViT-… →「安装」**。
2. 在**「执行者」**中新建**「自动软件」**执行者，插件 `model.dinov2`，操作为所需模型的操作
   （`dinov2_small_embed`、`dinov2_base_embed`、`dinov2_large_embed` 或 `dinov2_giant_embed`）。
   **执行者就是模型的选择**：要用两个模型，就建两个执行者。
3. 在任务描述中用一行 `in:` 指定要处理的内容——**相对于项目文件夹**的路径，可以是文件或文件夹
   （包括子文件夹；支持 png、jpg、jpeg、webp、bmp、tif）：

   ```
   in: frames/scene1
   ```

4. 可选——一行 `device:`：`auto`（有显卡时用显卡）、`cuda` 或 `cpu`。同样的默认值也是插件记录的设置。
5. 把任务分配给第 2 步的执行者并启动。

结果是任务产物中的 `J-N-dinov2-<变体>.json`，旁边是输出日志 `J-N-console.log`。结果中的向量维度（`dim`）
与模型一致：S — 384，B — 768，L — 1024，g — 1536。

## 结果文件中有什么

| 字段 | 含义 |
|---|---|
| `model`、`device`、`dim` | 模型、设备、向量维度 |
| `files` | 按顺序列出处理过的图片 |
| `cosine` | CLS 向量的余弦相似度矩阵：`cosine[i][j]` 取值 −1 到 1，越接近 1 越相似 |
| `images[].cls` | 图片的 CLS 向量——用于比较的全局特征 |
| `images[].patchMean` | patch 向量的平均值——另一种全局特征 |

---

## 许可证

| | |
|---|---|
| 模型权重 | **Apache-2.0**——四个模型都是：`facebook/dinov2-small`、`-base`、`-large`、`-giant` 的 `cardData.license` = `apache-2.0`，仓库公开（`gated` = false）；于 18.12.2026 通过 `https://huggingface.co/api/models/<仓库>` 核对 |
| 商业使用 | 允许 |
| 必须做到 | 保留许可证文本和版权声明 |
| 许可证文本 | https://www.apache.org/licenses/LICENSE-2.0 |
| 生成费用 | **无**——由您的电脑计算 |
| 调用代码 | 自有（在插件清单中）；库 torch（BSD-3）和 transformers（Apache-2.0） |

---

## 错误

* **「模型「DINOv2-ViT-…」未安装」**——权重不在；在模型记录上点击「安装」（**设置 → 模型**）并等待安装完成。
* **「模型目录中没有模型「…」」**——目录中没有该记录（已删除或改名）：插件操作按上表中的确切名称查找。
* **「DINOv2: no input」**——任务描述中没有 `in:` 行。
* **「DINOv2: no images in …」**——文件夹中没有支持格式的图片。
* **ModuleNotFoundError: torch / transformers**——路径字段指向的 Python 没有这些库；点击「安装」或指定其他环境。
* **CUDA out of memory**——显存不足：换小一点的模型或设置 `device: cpu`。
