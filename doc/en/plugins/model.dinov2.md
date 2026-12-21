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

The plugin has four actions, one per model. Every model has **a record in the model catalogue**
showing the weights size and the Install button.

| Catalogue record | Action (tool) | HuggingFace model | Parameters | Vector | Weights `model.safetensors` | Where to run |
|---|---|---|---|---|---|---|
| `DINOv2-ViT-S-14` | `dinov2_small_embed` | `facebook/dinov2-small` (ViT-S/14) | 21M | 384 | 88,249,960 bytes (~84 MiB) | CPU or GPU |
| `DINOv2-ViT-B-14` | `dinov2_base_embed` | `facebook/dinov2-base` (ViT-B/14) | 86M | 768 | 346,345,912 bytes (~330 MiB) | CPU or GPU |
| `DINOv2-ViT-L-14` | `dinov2_large_embed` | `facebook/dinov2-large` (ViT-L/14) | 300M | 1024 | 1,217,522,888 bytes (~1.13 GiB) | GPU preferred |
| `DINOv2-ViT-g-14` | `dinov2_giant_embed` | `facebook/dinov2-giant` (ViT-g/14) | 1.1B | 1536 | 4,546,005,432 bytes (~4.23 GiB) | GPU with 8 GB+ |

The giant model is marked "single instance": two such runs never start at once, the second
task waits.

---

## Where to choose the model and where the weights go

**Choose and install a model:** **Settings → Models → DINOv2-ViT-S-14** (or another of the
four) → **Install**. The button installs:

* the weights — `config.json`, `preprocessor_config.json`, `model.safetensors` — into **the
  models directory from the server settings**: `<models repository>/models/dinov2/<variant>`,
  where the variant is `small`, `base`, `large` or `giant`;
* the `dinov2-python` package (see "Program" below) if it is not there yet.

The models directory is the **"Models repository"** field of your own server form
(**Settings → Servers**, `storage.modelsRepo` in config.json). If drive C: is almost full,
put this directory on another drive (for example M:) and the DINOv2 weights go there too.

**The program never goes online.** The call reads weights only from that directory
(`HF_HUB_OFFLINE=1`, `local_files_only`), and `HF_HOME` and `TORCH_HOME` are moved next to the
weights (`<repository>/models/dinov2/.hf-home`, `.torch`). Nothing is written to the user's
HuggingFace cache (`%USERPROFILE%\.cache\huggingface`). If the model is not installed the
action **refuses before starting**: "Model "DINOv2-ViT-S-14" is not installed: its weights are
not in … Install the model: Settings → Models → … → Install". There is no silent download.

> If you called plugin version 1 (release 1.223), the weights may already sit in
> `%USERPROFILE%\.cache\huggingface\hub\models--facebook--dinov2-*`. Plugin version 2 does not
> read them, so these folders can be deleted to free space on C:.

---

## Program

You need **Python with torch and transformers**. The same Install button of the model record
installs it, and so does the **Install** button in the plugin row (**Settings → Plugins and
MCP**): the `dinov2-python` package — a Python 3.12 build is downloaded and torch (CUDA 12.4),
transformers and Pillow are installed into it — about 2.6 GB, 10–30 minutes (hours on a slow
link). The torch wheel (`torch-2.6.0+cu124-cp312-cp312-win_amd64.whl`, ~2.5 GB) is downloaded by
the program itself, like the other package files: its size is shown in the install window from
the first second, progress goes by bytes, and an interrupted download (pause, network drop,
server restart) **resumes** where it stopped on the next **Install**. The pip steps then take it
from disk; they declare an approximate volume of their own, and the progress bar moves as they
pass. After a successful install the wheel is removed from the package directory. A separate Python
is intentional: a system Python usually has no torch, so the program is not looked up in `PATH`.

The package goes into the **packages install folder** from the server settings (empty —
`<models repository>/packages`). During the install the pip cache (`PIP_CACHE_DIR`),
`TORCH_HOME`, `HF_HOME` and the temporary directory (`TMP`/`TEMP`) are moved to
`<packages folder>/.cache` as well: torch wheels with CUDA weigh several gigabytes, and by
default pip would keep them on drive C:. The `.cache` folder can be cleaned after the install.

If you already have an environment with these libraries (including Linux and macOS, where the
package does not exist), put its `python` (`python.exe`) into the path field.

---

## How to put a task on the model you need

1. Install the model (see above): **Settings → Models → DINOv2-ViT-… → Install**.
2. In **Executors** create an **auto software** executor, plugin `model.dinov2`, operation —
   the action of the model you need (`dinov2_small_embed`, `dinov2_base_embed`,
   `dinov2_large_embed` or `dinov2_giant_embed`). **The executor is the model choice**: to work
   with two models create two executors.
3. In the task description name what to process with an `in:` line — a path **relative to the
   project folder**, a file or a folder (subfolders included; png, jpg, jpeg, webp, bmp, tif):

   ```
   in: frames/scene1
   ```

4. Optionally — a `device:` line: `auto` (GPU when present), `cuda` or `cpu`. The same default
   is a setting of the plugin record.
5. Assign the task to the executor from step 2 and start it.

The result is `J-N-dinov2-<variant>.json` in the task artifacts, next to the output log
`J-N-console.log`. The vector size in the result (`dim`) matches the model: S — 384,
B — 768, L — 1024, g — 1536.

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
| Model weights | **Apache-2.0** — all four models: `facebook/dinov2-small`, `-base`, `-large` and `-giant` have `cardData.license` = `apache-2.0`, the repositories are open (`gated` = false); checked with `https://huggingface.co/api/models/<repository>` on 18.12.2026 |
| Commercial use | allowed |
| Obligations | keep the licence text and the copyright notice |
| Licence text | https://www.apache.org/licenses/LICENSE-2.0 |
| Payment for generation | **none** — your computer does the work |
| Calling code | our own (in the plugin manifest); libraries torch (BSD-3) and transformers (Apache-2.0) |

---

## Errors

* **"Model "DINOv2-ViT-…" is not installed"** — the weights are missing; press Install on the
  model record (**Settings → Models**) and wait for the install to finish.
* **"model "…" is not in the model catalogue"** — the record is not in the catalogue (deleted
  or renamed): the plugin operation looks it up by the exact name from the table above.
* **"DINOv2: no input"** — the task description has no `in:` line.
* **"DINOv2: no images in …"** — the folder has no images of supported formats.
* **ModuleNotFoundError: torch / transformers** — the path field points to a Python without
  these libraries; press Install or point to another environment.
* **CUDA out of memory** — not enough GPU memory: take a smaller model or set `device: cpu`.
