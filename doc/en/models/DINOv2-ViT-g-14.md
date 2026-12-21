# DINOv2-ViT-g-14

**Placement:** LOCAL (runs on this computer)
**Connection:** plugin `model.dinov2`, action `dinov2_giant_embed`, software executor
**API key:** not needed
**What it does:** image features: a 1536-d vector per image and an image similarity matrix

**DINOv2** model `facebook/dinov2-giant` (Meta): an image encoder with 1.1B parameters. It does not generate
anything: for a project image or a folder of images it computes feature vectors used to find
similar images, group frames and match a frame against a reference. Details on the call and on
the result file are in the `model.dinov2` plugin document.

This is **not an AI executor**: the record has no skills, auto-pick never takes it and an AI
executor does not run on it. The record exists to **choose the model, see the weights size and
install them with the Install button**.

## Installation

**Settings → Models → DINOv2-ViT-g-14 → Install**. It installs:

* **the `dinov2-python` package**: Python 3.12 + torch (CUDA 12.4) + transformers + Pillow,
  about 3 GB, shared by all four DINOv2 models (if it is already there it is only checked);
* **the weights** `config.json`, `preprocessor_config.json` and `model.safetensors` (4,546,005,432 bytes,
  ~4.23 GiB) into **the models directory from the server settings**: `<models directory>/models/dinov2/giant`.

The models directory is the "Models repository" field of your own server form (**Settings → Servers**)
(`storage.modelsRepo`); on a computer with an almost full C: drive put it on another drive,
for example M:. The package goes to the packages directory from the same settings, and so do
the pip, torch and temporary caches of the install (`<packages directory>/.cache`). Nothing is
written to the user's HuggingFace cache (`%USERPROFILE%\.cache\huggingface`).

Downloads resume after interruption. Until the files are in place the model cannot be active,
and the action `dinov2_giant_embed` **refuses before starting** with "Model "DINOv2-ViT-g-14" is not installed…
Install the model": the program never downloads weights by itself and never goes online
(`HF_HUB_OFFLINE=1`).

## How to put a task on this model

1. In **Executors** create an **auto software** executor, plugin `model.dinov2`, operation
   **`dinov2_giant_embed`**. The executor is the model choice: another model means another executor
   (`dinov2_small_embed`, `dinov2_base_embed`, `dinov2_large_embed`, `dinov2_giant_embed`).
2. In the task description put an `in:` line with an image file or folder relative to the
   project folder and, if needed, `device: cpu|cuda|auto`.
3. Assign the task to this executor and start it. The result is `J-N-dinov2-giant.json` in the
   task artifacts, field `dim` = **1536**.

## Licence

| | |
|---|---|
| Model weights | **Apache-2.0** (`cardData.license` = `apache-2.0`, the repository is open, `gated` = false) |
| Commercial use | allowed |
| Obligations | keep the licence text and the copyright notice |
| Licence text | <https://huggingface.co/facebook/dinov2-giant> (model card), <https://www.apache.org/licenses/LICENSE-2.0> |
| Fee per generation | none: your computer does the work |

Licence and sizes were taken from HuggingFace on 18.12.2026 (`/api/models/facebook/dinov2-giant?blobs=true`).

## Hardware requirements

| | |
|---|---|
| Disk space | **~4.6 GB** of weights + ~3 GB for the `dinov2-python` package (one for all DINOv2 models) |
| RAM | 4 GB or more |
| GPU | a GPU with 8 GB of VRAM or more is required |
| OS | the `dinov2-python` package is built for Windows; on Linux/macOS point the plugin to your own Python with torch and transformers |
