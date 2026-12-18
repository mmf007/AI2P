# DINOv2 (Meta) — the `model.dinov2` plugin

**What it does:** runs the **DINOv2** model family (Meta) locally, on this computer. It is an
image encoder: for a project image or a folder of images it computes **feature vectors** and a
**similarity matrix** of the images. It is not a generator — it draws nothing — but it tells
which frames are alike, groups them and matches a frame against a reference (for example, to
check that a video character has not "drifted").

Models: https://huggingface.co/facebook/dinov2-base (and the sibling `-small`, `-large`, `-giant`)
Sources: https://github.com/facebookresearch/dinov2

---

## The four models of the family

The plugin has four actions, one per model. Each can be made a separate software executor.

| Action (tool) | HuggingFace model | Parameters | Vector size | Weights | Where to run |
|---|---|---|---|---|---|
| `dinov2_small_embed` | `facebook/dinov2-small` (ViT-S/14) | 21M | 384 | ~88 MB | CPU or GPU |
| `dinov2_base_embed` | `facebook/dinov2-base` (ViT-B/14) | 86M | 768 | ~346 MB | CPU or GPU |
| `dinov2_large_embed` | `facebook/dinov2-large` (ViT-L/14) | 300M | 1024 | ~1.2 GB | GPU preferred |
| `dinov2_giant_embed` | `facebook/dinov2-giant` (ViT-g/14) | 1.1B | 1536 | ~4.5 GB | GPU with 8 GB+ |

The weights **download themselves on the first call** of a model into the HuggingFace cache of
this computer (`%USERPROFILE%\.cache\huggingface`, `~/.cache/huggingface`); after that the work
needs no network. The giant model is marked "single instance": two such runs never start at
once, the second task waits.

---

## Program

You need **Python with torch and transformers**. The **Install** button in the plugin row
(**Settings → Plugins and MCP**) installs our `dinov2-python` package: a Python 3.12 build is
downloaded and torch (CUDA 12.4), transformers and Pillow are installed into it — about 3 GB,
10–30 minutes. A separate Python is intentional: a system Python usually has no torch, so the
program is not looked up in `PATH`.

If you already have an environment with these libraries (including Linux and macOS, where the
package does not exist), put its `python` (`python.exe`) into the path field.

---

## How to set up a task

1. Create a **software** executor, plugin `model.dinov2`, operation — the model you need.
2. In the task description name what to process with an `in:` line — a path **relative to the
   project folder**, a file or a folder (subfolders included; png, jpg, jpeg, webp, bmp, tif):

   ```
   in: frames/scene1
   ```

3. Optionally — a `device:` line: `auto` (GPU when present), `cuda` or `cpu`. The same default
   is a setting of the plugin record.

The result is `J-N-dinov2-<model>.json` in the task artifacts, next to the output log
`J-N-console.log`.

## What the result file holds

| Field | Meaning |
|---|---|
| `model`, `device`, `dim` | model, device, vector size |
| `files` | the processed images in order |
| `cosine` | cosine similarity matrix of the CLS vectors: `cosine[i][j]` from −1 to 1, the closer to 1 the more alike |
| `images[].cls` | the CLS vector of the image — the global feature you compare |
| `images[].patchMean` | the mean of the patch vectors — another global feature |

---

## Licence

| | |
|---|---|
| Model weights | **Apache-2.0** — all four models (https://huggingface.co/facebook/dinov2-base, field `license`; checked 17.12.2026) |
| Commercial use | allowed |
| Payment for generation | **none** — your computer does the work |
| Calling code | our own (in the plugin manifest); libraries torch (BSD-3) and transformers (Apache-2.0) |

---

## Errors

* **"DINOv2: no input"** — the task description has no `in:` line.
* **"DINOv2: no images in …"** — the folder has no images of supported formats.
* **ModuleNotFoundError: torch / transformers** — the path field points to a Python without
  these libraries; press Install or point to another environment.
* **CUDA out of memory** — not enough GPU memory: take a smaller model or set `device: cpu`.
* **No access to huggingface.co on the first call** — the weights are not downloaded yet;
  internet access is needed (or a proxy in `HTTPS_PROXY`).
