# DINOv2-ViT-L-14

**部署：** 本地（在本机运行）
**连接方式：** 插件 `model.dinov2`，操作 `dinov2_large_embed`，「自动软件」执行者
**API 密钥：** 不需要
**功能：** 图像特征——每张图片一个 1024 维向量，以及图片之间的相似度矩阵

**DINOv2** 模型 `facebook/dinov2-large`（Meta）：图像编码器，参数量 3 亿。它不生成内容，而是对项目中的图片或图片文件夹计算特征向量，用于查找相似图片、对画面分组以及与参考图比对。调用方式和结果文件详见插件 `model.dinov2` 的文档。

这**不是 AI 执行者**：记录没有技能，自动选择不会选它。记录的用途是**选择模型、查看权重大小并用「安装」按钮安装权重**。

## 安装

**设置 → 模型 → DINOv2-ViT-L-14 →「安装」**。安装内容：

* **`dinov2-python` 包**：Python 3.12 + torch（CUDA 12.4）+ transformers + Pillow，约 3 GB，四个 DINOv2 模型共用；
* **权重** `config.json`、`preprocessor_config.json`、`model.safetensors`（1,217,522,888 字节，约 1.13 GiB），放入**服务器设置中的模型目录**：`<模型目录>/models/dinov2/large`。

模型目录即 本服务器表单（**设置 → 服务器**）中的「模型仓库」字段（`storage.modelsRepo`）；C 盘快满时请放到其他磁盘，例如 M:。包放在同一设置中的包目录，pip、torch 缓存和安装临时文件也在那里（`<包目录>/.cache`）。用户的 HuggingFace 缓存（`%USERPROFILE%\.cache\huggingface`）中不会写入任何内容。

权重未就位时，操作 `dinov2_large_embed` 会**在启动前拒绝**并提示「请安装模型」：程序本身不会下载权重，也不联网（`HF_HUB_OFFLINE=1`）。

## 如何把任务交给这个模型

1. 在「执行者」中新建「自动软件」执行者，插件 `model.dinov2`，操作 **`dinov2_large_embed`**。执行者即模型选择，换模型就换执行者。
2. 在任务描述中写一行 `in:`，指定相对于项目文件夹的图片文件或文件夹；需要时加 `device: cpu|cuda|auto`。
3. 把任务分配给该执行者并启动。结果是任务产物中的 `J-N-dinov2-large.json`，字段 `dim` = **1024**。

## 许可证

| | |
|---|---|
| 模型权重 | **Apache-2.0**（`cardData.license` = `apache-2.0`，仓库公开，`gated` = false） |
| 商业使用 | 允许 |
| 必须做到 | 保留许可证文本和版权声明 |
| 许可证文本 | <https://huggingface.co/facebook/dinov2-large>，<https://www.apache.org/licenses/LICENSE-2.0> |
| 生成费用 | 无——由您的电脑计算 |

许可证和大小于 18.12.2026 通过 HuggingFace 查询获得。

## 硬件要求

| | |
|---|---|
| 磁盘空间 | 权重 **约 1.2 GB** + `dinov2-python` 包约 3 GB |
| 内存 | 4 GB 及以上 |
| 显卡 | 建议使用 4 GB 及以上显存的显卡 |
