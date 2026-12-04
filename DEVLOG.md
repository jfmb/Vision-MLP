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