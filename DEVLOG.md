# Devlog #001 — Project Kickoff

**Date:** December 4, 2026  
**Project:** VisionMLP  
**Status:** Initial setup

## Overview

Today marks the beginning of VisionMLP, a personal project focused on developing a custom Optical Character Recognition (OCR) system using C# and Unity.

The goal is to build a license plate recognition simulator using a neural network implemented from scratch, rather than relying on existing OCR engines or machine learning frameworks.

This project will explore the fundamentals of computer vision, image processing and neural networks through a practical 3D simulation.

## Main Objectives

- Develop a custom Multilayer Perceptron (MLP) in C#.
- Implement image preprocessing and character segmentation.
- Generate and use a dataset for alphanumeric character recognition.
- Train and evaluate the neural network.
- Integrate the recognition system into a Unity simulation.
- Visualize the recognition process and its results.

## Development Environment

The initial development environment includes:

| Tool | Purpose |
|---|---|
| Unity | 3D simulation |
| Unity CLI | Unity project automation |
| C# | Core implementation |
| Rider | Development environment |
| GitHub | Version control and project documentation |
| Gentle-Pi | AI development orchestration |
| Junie | Implementation planning |

## Initial Architecture

The initial architecture will use two lightweight infrastructure components:

- **ServiceLocator:** Centralized access to application services.
- **EventQueue:** Decoupled communication between independent components.

The intention is to keep the implementation modular without introducing unnecessary architectural complexity.

The OCR and neural network implementation will remain independent of Unity wherever possible, allowing the core recognition system to be reused in other applications.

## Initial Technical Decisions

- Implement the MLP from scratch in C#.
- Use traditional image processing techniques for preprocessing and character segmentation.
- Train the model offline and load the trained model into Unity for inference.
- Focus initially on Spanish license plates.
- Keep the simulation and recognition engine as separate components.

## Next Steps

1. Prepare the Unity project structure.
2. Implement the initial infrastructure.
3. Build the camera capture pipeline.
4. Develop the image preprocessing system.
5. Implement character segmentation.

## Notes

The project prioritizes understanding and implementing the underlying algorithms over integrating ready-made solutions.

The main objective is to create a compact, technically demonstrable computer vision project suitable for a software development portfolio.

# Devlog #002 — Technical Design

**Date:** December 4, 2026  
**Status:** Technical design defined — implementation planning

## Project Direction

The initial project concept has evolved into a more complete Automatic License Plate Recognition (ALPR) system.

VisionMLP will support two image sources:

- Synthetic images captured from Unity 3D scenes.
- Real photographs of vehicles loaded from external image files.

Both sources will use the same detection, segmentation and recognition pipeline.

The objective is to build a complete Computer Vision and Machine Learning demonstration using classical image-processing techniques and a custom Multilayer Perceptron implemented in C#.

## 1. Neural Network Core

The neural network will be implemented from scratch in pure C#, without external machine-learning frameworks or Unity dependencies.

Initial architecture:

- 784 input values (28 × 28 pixels).
- One hidden layer with 128 neurons.
- 36 output classes (A-Z and 0-9).
- ReLU activation for the hidden layer.
- Softmax activation for the output layer.
- Cross-Entropy loss.
- Stochastic Gradient Descent (SGD) optimizer.

The architecture will support configurable hidden-layer sizes while keeping the implementation simple.

Core responsibilities include forward propagation, backpropagation, training, inference and model persistence.

## 2. Computer Vision Pipeline

Computer Vision will also be implemented as a pure C# module, independent of Unity and the neural network.

The processing pipeline will include:

1. Image preprocessing: grayscale conversion, noise reduction and binarization.
2. Plate localization: automatic detection of candidate license plate regions.
3. Candidate validation: evaluation using contours and geometric properties.
4. ROI extraction: cropping the detected license plate.
5. Character segmentation: identifying and separating individual characters.
6. Character normalization: resizing characters to 28 × 28 pixels.
7. MLP input preparation: converting normalized images into 784 float values.

The initial plate detector will use classical Computer Vision techniques.

The system must not rely on predefined plate positions, vehicle geometry or information about how the plate was generated.

YOLO, CNNs and external ML frameworks are outside the initial implementation scope.

## 3. Unity License Plate Generation

Unity will support two ways of generating synthetic license plates:

**TMP_Text**
- World Space Canvas with dynamically generated text.
- Random license plate sequences.

**Image-based plates**
- World Space Canvas containing a license plate image or texture.
- Different visual styles and character representations.

In both cases, the recognition system must work exclusively with the rendered camera image.

It must never read TMP_Text contents, access the original plate texture or use generation metadata to obtain the correct result.

This ensures that synthetic Unity images exercise the same OCR pipeline as real photographs.

## 4. Real Photograph Support

The system will also accept external photographs of vehicles.

The same automatic localization and recognition pipeline will process these images without requiring any Unity-specific information.

Initial evaluation will focus on reasonably clear photographs with visible license plates.

Real photographs will be kept in a separate evaluation dataset to measure how well the system generalizes beyond synthetic images.

## 5. Dataset Generation

Dataset generation will be divided into two independent responsibilities.

**Plate Generator**
- Generates random license plate sequences.
- Maintains the relationship between each plate and its ground-truth text.

**Image Dataset Generator**
- Generates visual samples from complete rendered license plates.
- Supports TMP_Text and image-based plates.
- Applies controlled variations such as typography, scale, illumination, perspective, blur and noise.

Character training samples will be cropped from complete rendered license plates rather than generated as isolated characters. This preserves more realistic visual characteristics.

Two datasets will be maintained:

**Character Dataset**
- Individual character images.
- Ground-truth character labels.
- Used to train the MLP.

**Plate Dataset**
- Complete license plate images.
- Ground-truth plate text.
- License plate and individual character bounding boxes.
- Used to evaluate localization, segmentation and complete OCR recognition.

Data will be separated into Training, Validation and Test partitions.

Variations of the same original plate must not leak across partitions.

Real photographs will initially form a separate evaluation set.

## 6. Training and Testing Scenes

Two Unity scenes are planned.

**Training Scene**
- Generate license plate sequences.
- Render synthetic plates using TMP_Text or images.
- Capture complete vehicle images.
- Generate labeled character samples.
- Train the MLP and display metrics.
- Save the trained model.

**Testing Scene**
- Load a previously trained model.
- Capture images using Unity cameras.
- Load external photographs.
- Run the same OCR pipeline on both sources.
- Display detected plates, segmented characters and recognized text.

## 7. Data Representation

Initial data contracts:

**ImageData**
- Width and height.
- Pixel format.
- Pixel data.

Supported initial formats:
- Gray8: one byte per pixel.
- RGB24: three bytes per pixel.

**MLP Input**
- `float[]` containing 784 values.
- Values normalized between 0 and 1.

**Character Labels**
- Integer indices from 0 to 35.
- Fixed ordering: A-Z followed by 0-9.

**Plate Annotations**
- Original image.
- Ground-truth text.
- Plate bounding box.
- Individual character bounding boxes.

Bounding-box coordinates will use pixel coordinates relative to the original image.

## 8. Model Persistence and Evaluation

The trained model will store:

- Serialization format version.
- Network configuration.
- Weights.
- Biases.

JSON will be used initially for serialization.

Evaluation metrics will include:

- Character accuracy.
- Complete plate accuracy.
- Training loss.
- Validation accuracy.
- Confusion matrix.
- Recognition errors.

Detection and segmentation performance will also be evaluated independently from character classification.

## 9. Architecture and Engineering Decisions

The project will use five main modules:

- `VisionMLP.Core`: neural network implementation.
- `VisionMLP.ComputerVision`: image processing and plate detection.
- `VisionMLP.OCR`: recognition orchestration and text reconstruction.
- `VisionMLP.Dataset`: synthetic data generation and dataset management.
- `VisionMLP.Unity`: Unity integration, cameras, scenes and UI.

The first four modules must remain independent of Unity.

Unity integration will use the existing ServiceLocator and EventQueue architecture where appropriate.

The implementation will follow SOLID and Clean Code principles pragmatically, avoiding unnecessary abstractions and overengineering.

## 10. Current Status and Next Steps

The functional architecture and initial technical decisions are defined.

No implementation has started yet.

Next steps:

1. Review the existing Unity project structure.
2. Validate the proposed architecture and assembly dependencies.
3. Produce an implementation plan with small, verifiable phases.
4. Review the plan before starting implementation.

The priority is a professional, functional and demonstrable portfolio project, not a commercial-grade ALPR product.