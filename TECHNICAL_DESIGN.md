# VisionMLP — Technical Design

**Project start:** December 4, 2026  
**Status:** Technical design defined — awaiting implementation planning  
**Unity version:** 6000.6.0f1  
**Language:** C#

## 1. Project Overview

VisionMLP is an educational and portfolio project implementing an Automatic License Plate Recognition (ALPR) system using classical Computer Vision techniques and a custom Multilayer Perceptron (MLP).

The project must support two image sources:

- Synthetic images captured from Unity 3D scenes.
- Real photographs of vehicles loaded from image files.

Both sources must use the same detection and recognition pipeline.

The objective is to demonstrate practical knowledge of Computer Vision, neural networks, C# architecture and Unity integration without relying on external machine-learning frameworks.

## 2. Architecture

The project is divided into five modules.

### Neural Network Core

A pure C# implementation, completely independent of Unity.

Responsibilities:
- MLP configuration and model representation.
- Forward propagation.
- Backpropagation.
- Activation functions.
- Loss calculation.
- Training and inference.
- Model serialization and loading.

Initial network configuration:
- Input: 784 values (28 × 28 pixels).
- Hidden layer: 128 neurons.
- Output: 36 classes (A-Z, 0-9).
- Hidden activation: ReLU.
- Output activation: Softmax.
- Loss: Cross-Entropy.
- Optimizer: Stochastic Gradient Descent (SGD).

The architecture must allow configurable hidden-layer sizes without introducing unnecessary framework complexity.

### Computer Vision

Pure C#, independent of Unity and the MLP.

Responsibilities:
- Image representation and processing.
- Grayscale conversion.
- Noise reduction and binarization.
- Automatic license plate localization.
- Candidate detection and validation.
- ROI extraction.
- Character segmentation.
- Character normalization.

The initial license plate detector will use classical Computer Vision techniques, including image contours and geometric properties.

Do not introduce YOLO, CNNs or external ML frameworks in the initial implementation.

### OCR

Coordinates the recognition pipeline.

Responsibilities:
- Process detected license plate regions.
- Coordinate character segmentation and normalization.
- Classify individual characters using the MLP.
- Reconstruct the recognized license plate text.

The OCR module must not depend on Unity.

### Dataset

Responsible for generating and organizing training and evaluation data.

Separate responsibilities into:

**Plate Generator**
- Generates random license plate sequences.
- Maintains the relationship between generated plates and their ground-truth text.

**Image Dataset Generator**
- Generates visual samples from complete rendered license plates.
- Supports TMP_Text and image-based license plates.
- Applies controlled visual variations.

Generate character samples by cropping characters from complete rendered plates, rather than drawing isolated characters independently.

Dataset types:

- Character dataset: individual labeled character images for MLP training.
- Plate dataset: complete license plate images, ground-truth text and bounding-box annotations.

Dataset partitions:
- Training.
- Validation.
- Test.

Prevent variations of the same original plate from leaking across partitions.

Maintain a separate initial evaluation set of real photographs. A large real-world dataset is not required for the first version.

### Unity Integration

The only module directly dependent on Unity.

Responsibilities:
- 3D vehicles and license plate generation.
- Camera capture.
- External image loading.
- Training and testing scenes.
- UI and result visualization.
- Coordination of the independent modules.

Use the existing ServiceLocator and EventQueue architecture where appropriate. Do not introduce Unity dependencies into the pure C# modules.

## 3. Image Sources and License Plates

The system must support:

**Unity-generated images**
- 3D vehicles.
- World Space Canvas with TMP_Text.
- World Space Canvas with a license plate image or texture.
- Camera captures of the complete vehicle.

**Real photographs**
- External image files containing vehicles.
- Automatic license plate localization.
- Character segmentation and recognition.

Important: the recognition system must operate exclusively on the captured or loaded image. It must never read TMP_Text contents, access the original plate texture or use known vehicle geometry to obtain the correct plate region.

Both image sources must follow exactly the same processing pipeline.

## 4. Computer Vision Pipeline

1. Image input.
2. Image preprocessing.
3. Automatic license plate localization.
4. Candidate validation.
5. License plate ROI extraction.
6. Character segmentation.
7. Character normalization.
8. MLP classification.
9. Text reconstruction.

The initial implementation should target reasonably clear images with visible license plates. Robustness against perspective, lighting, blur and occlusion should be evaluated progressively.

## 5. Data Contracts

### ImageData

Common image representation:

- Width.
- Height.
- Pixel format.
- Pixel data.

Initial formats:
- Gray8: one byte per pixel.
- RGB24: three bytes per pixel.

### MLP Input

- `float[]` containing 784 normalized values.
- Pixel values normalized between 0 and 1.

### Character Labels

36 classes:
- Indices 0-25: A-Z.
- Indices 26-35: 0-9.

Use a fixed and documented class ordering.

### Plate Annotations

Store:
- Original image.
- Ground-truth license plate text.
- License plate bounding box.
- Individual character bounding boxes.

Bounding-box coordinates are expressed in pixels relative to the original image.

### Model Persistence

Store:
- Serialization format version.
- Network configuration.
- Weights.
- Biases.

Use JSON initially for simplicity and inspectability.

## 6. Unity Scenes

### Training Scene

- Generate plate sequences.
- Generate visual plates using TMP_Text or images.
- Render complete vehicles and capture images.
- Generate labeled character samples and annotations.
- Train the MLP.
- Display training metrics.
- Save the trained model.

Training should be controllable and reproducible; continuous vehicle movement is not required.

### Testing Scene

- Load a previously trained model.
- Capture images using a Unity camera.
- Load external photographs.
- Run the same OCR pipeline on both sources.
- Display detected plate regions, segmented characters and recognized text.

Show useful evaluation metrics, including:
- Character accuracy.
- Complete plate accuracy.
- Training loss.
- Validation accuracy.
- Confusion matrix.
- Recognition errors.

## 7. Architecture and Code Standards

- Keep the Neural Network Core and Computer Vision independent of Unity.
- Use separate assemblies (`.asmdef`) for the independent modules.
- Keep dependencies explicit and minimal.
- Use SOLID and Clean Code pragmatically.
- Avoid overengineering and unnecessary abstractions.
- Keep classes small and responsibilities clear.
- Use the existing ServiceLocator and EventQueue conventions in Unity integration.
- Do not introduce unnecessary event types or infrastructure.
- Prefer direct method calls for straightforward module interactions.
- Do not modify working legacy components unnecessarily.

## 8. Implementation Scope

Prioritize a functional and demonstrable MVP.

Do not implement:
- CNNs or YOLO.
- Generic neural network frameworks.
- Multiple optimizers.
- Distributed training.
- Complex dataset-management infrastructure.
- General-purpose object detection.

The project should demonstrate a complete pipeline with understandable and measurable results.

## 9. Current Status

The functional architecture and initial technical decisions have been defined.

No implementation has started.

The next task is to inspect the existing Unity project and produce a practical implementation plan.

---

# Instructions for Junie

Review this technical design and inspect the existing project structure before proposing implementation changes.

Your task is planning and technical validation only. Do not implement anything yet.

1. Inspect the existing project and identify relevant infrastructure, conventions and constraints.
2. Compare the proposed architecture with the actual project.
3. Identify technical risks, inconsistencies or decisions that need adjustment.
4. Propose the final folder and assembly structure.
5. Define module dependencies and implementation boundaries.
6. Divide implementation into small, ordered and independently verifiable phases.
7. Identify essential tests for each phase.
8. Estimate implementation effort at a high level.

Keep the plan pragmatic and focused on a professional portfolio MVP.

Do not create folders, assemblies, scripts or scenes at this stage.

Do not redesign agreed requirements without explaining the technical reason.

The output should be a concise implementation plan that can subsequently be executed by Pi.