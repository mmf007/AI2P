# Hy4.1-Flash

**部署位置:** 云端（Tencent，**通过 OpenRouter 网关**）
**接入方式:** `provider: openai-compatible`，`baseUrl: https://openrouter.ai/api/v1`，
模型 `tencent/hy4.1-flash`
**密钥引用:** `openrouter.apiKey`

Tencent 于 2026-12-24 发布该模型；它通过任务 T-1054-S0（2026-12-28 的厂商巡检）进入
AI2P 模型目录。标识符 `tencent/hy4.1-flash`、价格与模态均已通过对公开目录 OpenRouter 的请求核对。

上下文 1 048 576 令牌，回复最多 65 536 令牌，每百万令牌 0,035 $ 和 0,1405 $，技能评分 78–83。
目录中最接近的记录是 **Inkling-2-Small**。

接受的输入：文本与 Markdown、源代码、图像。

## 如何获取密钥

**通过网关的所有模型共用一个密钥** —— Muse-Spark-1.2、
Nemotron-3-Ultra、Ling-3.0-Flash 和这一条
引用的都是同一个 `openrouter.apiKey`。

1. 在 [openrouter.ai](https://openrouter.ai/) 上注册。
2. 充值余额：**Credits → Add credits**。
3. 打开 [openrouter.ai/keys](https://openrouter.ai/keys) → **Create key**。
4. 复制那个值（只显示一次，以 `sk-or-` 开头）。
5. 在 AI2P 中：**设置 → 名录 → AI 模型 → Hy4.1-Flash →「设置 API 密钥」**。

## 限制与价格

| | |
|---|---|
| 上下文 | 1 048 576 令牌 |
| 最大响应 | 65 536 令牌 |
| 输入价格 | 每 100 万令牌 0,035 $ |
| 输出价格 | 每 100 万令牌 0,1405 $ |

**模型标识符未经真实调用验证。**通过网关的模型，标识符写的是带厂商前缀的完整
标识串（`tencent/hy4.1-flash`）。请向 `https://openrouter.ai/api/v1` 发送
`GET /models` 请求核对 —— 这个列表网关不用密钥也会给。

## 许可证

| | |
|---|---|
| 生成结果的条款 | 由**模型的所有者**决定，而不是网关：「Your ownership rights in the Output are set forth in the Model Terms for each Model you use」 |
| 商业使用 | 请看网关上模型卡片里的 Model Terms —— 网关负责的是转发，不是权利 |
| 必须遵守什么 | 同时遵守网关和模型所有者的条款；所有者随时有权修改自己的条款 |
| 条款原文 | <https://openrouter.ai/terms>（2026.07.29 版）以及模型卡片上的 Model Terms |
| 生成费用 | 按令牌计费 —— 费率见「限制与价格」一节 |

模型权重公开：HuggingFace 仓库 `tencent/Hy4.1-flash`（`gated=false`），许可证为
**Tencent Hy License 1.0**——以 Apache 2.0 为基础并附加条款。允许商业使用，但以服务形式出售模型访问者，
若 12 个月收入超过 5000 万美元，或用于月活跃用户超过 1 亿的产品，则需要腾讯的单独许可。原文：
<https://huggingface.co/tencent/Hy4.1-flash/blob/main/LICENSE>，2026-12-28 阅读。
通过网关使用时，适用模型所有者与网关的条款。

网关自己这边**尽可能拒绝让接入的提供商用数据做训练**，但它不为别人的条款是否准确
负责，而且明确说明了这一点。

结果条款沿用记录 Inkling-2-Small 的文档；2026-12-28 的巡检没有重新阅读其原文——商业发布前请打开表中的链接。

## 硬件要求

没有任何要求：计算在提供商一侧。需要能访问 `openrouter.ai` 的互联网连接。

## 常见错误

* **404「No endpoints found」** —— 丢了厂商前缀，或者网关那边的标识串变了。
* **402「Insufficient credits」** —— OpenRouter 的余额没有充值。
