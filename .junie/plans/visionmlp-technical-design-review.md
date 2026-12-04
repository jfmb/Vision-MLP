---
sessionId: session-261204-171348-z3hq
---

# Requirements

### Goal and scope
Validate `TECHNICAL_DESIGN.md` against the Unity project and deliver a pragmatic path to a working classical-vision ALPR MVP using the defined MLP. Preserve the documented 36-class, 28×28 input model and the requirement that Unity captures and external photographs use the same image-only recognition pipeline. Exclude CNNs, YOLO, external ML frameworks, and broad asset/data exploration.

### Current project state
- Unity project root: `Vision-MLP/`; Unity version is `6000.6.0f1` in `ProjectSettings/ProjectVersion.txt`.
- `Packages/manifest.json` includes UGUI, TextMesh Pro assets in `Assets/TextMesh Pro`, Input System, URP, and Unity Test Framework `1.8.0`; no external CV or ML dependency was found in the manifest.
- No `.asmdef` files or `Assets/Tests/**/*.cs` sources were found. The 49 scripts under `Assets/Code/` are existing service, localization, and platform infrastructure; no ALPR implementation was found in the scoped code inspection.
- `Assets/Scenes/Scene00.unity` contains the service bootstrap; `Assets/Scenes/Scene01_Vision_MLP.unity` contains a basic UI, button, TMP text, and input module, not an ALPR workflow. Both scenes are enabled in `ProjectSettings/EditorBuildSettings.asset`.
- Existing serialized service components use `Assembly-CSharp` (`ServicesInstaller`, `EventQueueInstaller`, `SimpleEventSender`). No files were modified, and no Editor/build/test operation was run during this read-only review.

### Established design decisions
The five logical responsibilities, pure-C# Core/ComputerVision/OCR boundaries, fixed MLP configuration, classical CV scope, image-only recognition, same pipeline for both sources, synthetic samples cropped from complete rendered plates, plate-group data splitting, and a small separate real-photo evaluation set are already established in `TECHNICAL_DESIGN.md`.

# Technical Design

### Review and recommended module boundaries
Use four new pure-C# assemblies and keep the Unity-facing logical module in the existing `Assembly-CSharp` host, as selected during clarification. This preserves current serialized services and avoids moving legacy scripts merely to create an assembly boundary.

| Assembly / logical module | Responsibility | References | Avoid |
|---|---|---|---|
| `VisionMLP.Core` | MLP model, forward/backpropagation, ReLU/softmax, cross-entropy, SGD, stable character-class ordering, model-state DTOs | No project assemblies or Unity | Unity APIs, CV, OCR, Dataset |
| `VisionMLP.ComputerVision` | `ImageData` (`Gray8`/`RGB24`), preprocessing, plate candidate extraction/validation, ROI, character segmentation and normalization | No project assemblies or Unity | Core/MLP, OCR, Unity |
| `VisionMLP.OCR` | Orchestrate CV output and Core classification; return text and per-character results | Core, ComputerVision | Unity, Dataset, ServiceLocator/EventQueue |
| `VisionMLP.Dataset` | Plate/character annotations, source grouping, labeled samples and train/validation/test partitioning | Core, ComputerVision | Unity rendering APIs, OCR, service infrastructure |
| Unity integration (logical `VisionMLP.Unity`, compiled in existing `Assembly-CSharp`) | TMP/texture plate rendering, camera capture, external image loading, scene orchestration, UI and Unity-specific persistence adapter | OCR, Dataset, ComputerVision | Being referenced by any pure-C# assembly; using truth text or source geometry during recognition |

Suggested locations are `Assets/Code/VisionMLP/{Core,ComputerVision,OCR,Dataset}` for the four assembly roots and `Assets/Code/VisionMLP/Unity` for Unity-facing scripts outside those asmdef folders. Put the shared EditMode tests under `Assets/Tests/EditMode/` and reference the pure assemblies. Leave existing `Assets/Code/Services/` and its `Assembly-CSharp` scene bindings in place. Use direct method calls for the synchronous OCR flow; the existing `ServiceLocator` and `EventQueue` are not needed for image processing.

### Dependency diagram
```mermaid
graph LR
U["Assembly-CSharp Unity host"] --> O[OCR]
U --> D[Dataset]
U --> V[ComputerVision]
O --> V
O --> C[Core]
D --> V
D --> C
```

### Contracts and end-to-end flow
- `ComputerVision` owns `ImageData`: dimensions, pixel format and byte pixels. The Unity host converts camera captures or loaded image files into this shared representation before invoking OCR.
- Keep plate and character bounding boxes in original-image pixel coordinates. `Dataset` records ground truth and source-plate identity; the runtime OCR request receives only image pixels.
- Keep character index order and model metadata consistent across training and inference. Normalize segmented glyphs to 28×28 grayscale and 784 values in `[0,1]` before Core classification.
- `OCR` calls localization, validation, segmentation, normalization, classification and reconstruction; expose intermediate boxes/segments for visualization and diagnostics.
- Training data is generated from complete TMP/image-rendered plates; crop character samples from those rendered plates. Assign source plates to partitions before creating visual variations to prevent leakage.
- `Scene00` remains the current bootstrap. The current `Scene01_Vision_MLP` can become the initial testing/demo surface after its UI is verified in Editor; add a training scene for generated samples, training metrics and model saving. Both Unity captures and external photographs enter the same OCR API.

### Implementation sequence and relative effort
The five delivery stages below order Core, CV, Dataset/training, OCR/Unity integration, then evaluation. Relative effort is `M` for Core, Dataset and integration, and `L` for classical localization/segmentation and real-image iteration; CV quality is the principal schedule uncertainty.

# Testing

### Validation approach
Use the already installed Unity Test Framework for deterministic EditMode tests against the pure assemblies. Keep tests focused on mathematical correctness, exact geometry/labels, and module-to-module behavior. Add Unity scene/input smoke checks only where the Editor/test runner can execute them; do not report an unrun build or Editor check as successful.

### Key scenarios
- Core: valid forward-pass dimensions, finite activations/loss, softmax probabilities summing to one, reproducible training with a fixed seed, and lower loss on a small separable fixture.
- ComputerVision: grayscale conversion and normalization; clear plate localization and candidate rejection; ROI bounds; expected character count/boxes; no-plate, multiple-candidate, touching-glyph and noisy-image cases.
- Dataset: fixed class ordering, image/label consistency, and proof that all variations from one source plate remain in one partition.
- OCR: pure pipeline integration from `ImageData` through candidate/character processing to reconstructed text, including no-candidate and low-confidence behavior once approved.
- Unity source parity: camera-captured and file-loaded inputs become equivalent `ImageData` and call the same OCR entry point; verify ground-truth text, original textures and known geometry are not passed into recognition.
- Evaluation: report character and complete-plate accuracy separately on synthetic holdouts and the distinct small real-photo set; surface errors and confusion counts rather than relying on training accuracy alone.

### Test changes
Add an EditMode test assembly referencing Core, ComputerVision, OCR and Dataset. Prefer programmatically generated image fixtures for deterministic CV tests; keep any real-photo set small, separately labeled, and never used to tune against the final test partition. Include a focused Unity integration smoke test only after confirming the test assembly can exercise the selected `Assembly-CSharp` host without migrating existing services.

# Risks and Decisions

### Established decisions
The no-CNN/no-YOLO scope, five logical responsibilities, MLP shape and activation/loss/optimizer, source-image-only inference, complete-plate synthetic rendering, partition leak prevention, and small independent real evaluation set are specified in `TECHNICAL_DESIGN.md`. The user selected the hybrid assembly boundary: preserve `Assembly-CSharp` and isolate pure logic in new assemblies.

### Inspection findings
No custom assemblies, ALPR scripts, or test sources were found in the scoped Unity code. Unity services are serialized in `Assembly-CSharp`; moving them just to host ALPR would widen scope and create avoidable scene-reference risk. The project already has Unity Test Framework, but contains no CV/ML package. `Scene01_Vision_MLP` is a UI shell rather than a recognition scene.

### Technical risks and recommendations
- Classical plate localization and segmentation are the largest algorithm risks without an external CV library. Begin with clear, mostly frontal plates and visible characters; expose candidate/segment overlays and test progressively against perspective, lighting, blur and occlusion.
- Synthetic-to-real generalization is uncertain. Vary plate rendering and capture conditions, partition by original plate before augmentation, and reserve real photographs for a distinct evaluation set.
- Segmentation errors propagate directly to OCR. Validate character boxes/count before tuning the classifier; include touching glyphs, plate borders and screws in edge cases.
- The 36-class classifier has no defined unknown/rejection contract. Recommend explicit per-character confidence and an unknown/low-confidence result instead of forcing every crop into a character.
- JSON model persistence is established, but no pure-C# JSON dependency is present. Keep Core Unity-free; recommend a versioned plain-data model DTO in Core and a JSON codec in the Unity host using a verified available serializer. Do not add a package or make Core depend on Unity without approval.
- Automatic plate-format/length constraints are not specified. Start with a configurable generated format and avoid hard-coding country-specific assumptions into OCR.

### Decisions requiring approval before implementation
1. Confirm the recommended location of JSON encoding in the Unity host while preserving the documented versioned JSON format and pure-C# Core.
2. Confirm confidence/rejection behavior for uncertain candidates and characters; the recommendation is to show a low-confidence/unknown character rather than silently force a class.
3. Set the first synthetic plate format and minimum real-photo evaluation acceptance thresholds after an initial baseline; neither is established by the design document.

### Verification limitation
This was a read-only source/configuration review. Scene runtime behavior, compiler compatibility of future asmdefs, serializer compatibility, image quality and actual recognition accuracy remain unverified until implementation and Unity Editor/test-runner validation.

# Delivery Steps

###   Step 1: Create the pure-C# MLP Core and verify its contracts
The project has a deterministic, independently testable MLP assembly implementing the documented character classifier.
- Add `VisionMLP.Core` under `Assets/Code/VisionMLP/Core/` with an asmdef and the configurable hidden-layer model, 784-value input, 36-class output, ReLU, stable softmax/cross-entropy and SGD.
- Define the documented character-index ordering and versioned model-state DTO without introducing Unity references or a generic ML framework.
- Add Core EditMode tests under `Assets/Tests/EditMode/` for dimensions, finite values, softmax behavior, deterministic training and a small loss-reduction fixture.
- Defer JSON codec placement until the serializer decision is approved; preserve the JSON format requirement in the eventual persistence path.

###   Step 2: Implement classical image processing and plate/character extraction
ComputerVision converts an image into validated plate and normalized character candidates, with deterministic geometric test coverage.
- Add `VisionMLP.ComputerVision` under `Assets/Code/VisionMLP/ComputerVision/` with an asmdef independent of Core and Unity.
- Implement `ImageData` for `Gray8`/`RGB24`, preprocessing, focused contour/geometric candidate detection, ROI extraction, character segmentation and 28×28 normalization.
- Add EditMode tests using generated pixel fixtures for clear plates, no plate, multiple candidates, invalid bounds, touching glyphs and intermediate-image geometry.
- Keep the initial assumptions constrained to reasonably clear, visible plates; retain intermediate candidate and segmentation results for later Unity visualization.

###   Step 3: Add Dataset contracts, synthetic samples and the training workflow
The training workflow generates labeled character samples from complete rendered plates and produces a trained model without partition leakage.
- Add `VisionMLP.Dataset` under `Assets/Code/VisionMLP/Dataset/` with an asmdef referencing Core and ComputerVision, and pure-C# annotation, sample and source-group partition logic.
- Add Unity-side plate sequence/render/capture orchestration under `Assets/Code/VisionMLP/Unity/`; render complete TMP/image plates and derive character crops from those images rather than independently drawing characters.
- Assign source plates to train/validation/test before applying variations; train the Core MLP and display training loss and validation accuracy.
- Add dataset tests for fixed labels, crop/annotation agreement and source-group split isolation; add the training scene while preserving the existing bootstrap scene.

###   Step 4: Connect OCR and both Unity image sources in the testing scene
A trained model recognizes images from either Unity capture or external files through one image-only OCR pipeline.
- Add `VisionMLP.OCR` under `Assets/Code/VisionMLP/OCR/` with an asmdef referencing only Core and ComputerVision; coordinate plate localization, segmentation, classification and text reconstruction through direct calls.
- Add Unity adapters for camera capture and external image loading that produce the same `ImageData`; ensure ground truth, source textures and known vehicle geometry are not available to the recognition call.
- Reuse `Assets/Scenes/Scene01_Vision_MLP.unity` as the initial testing/demo screen after verifying its current UI, or add a dedicated testing scene if repurposing it is unsuitable.
- Add OCR pipeline tests for complete recognition, no candidates and confidence handling; verify both image sources reach the same OCR entry point and display candidate regions, character boxes and text.

###   Step 5: Measure the MVP on held-out synthetic and real photographs
The completed pipeline reports separate character- and plate-level results on a small independent real-photo evaluation set.
- Add a small manually annotated real-photo evaluation set, separate from synthetic train/validation/test data, without broad dataset acquisition.
- Calculate and display character accuracy, complete-plate accuracy, validation accuracy, confusion counts and recognition errors in the training/testing workflow.
- Verify variations from a source plate never cross partitions and real evaluation images are not used to fit or tune the model.
- Establish initial acceptance thresholds from the measured baseline and record limitations for perspective, lighting, blur and occlusion.