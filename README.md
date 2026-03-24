# Hartford AI Training: Document Intelligence Lab 🚀

Welcome to the **Advanced Document Intelligence Lab**. This repository contains a production-grade AI pipeline built using **.NET 8**, **Angular**, and **Google Gemini**.

## 🎯 Project Overview
This lab demonstrates how to build a scalable, asynchronous document processing system that extracts structured data from complex PDFs using Generative AI.

### Key Features:
*   **Structured AI Extraction**: Uses Google Gemini to turn unstructured PDF text into validated JSON data.
*   **Async Pipeline**: Implements a background processing queue with Job ID tracking and status polling.
*   **Validation Layer**: Built-in rules to verify AI outputs (Policy numbers, Dates, Names).
*   **Modern Frontend**: A responsive Angular dashboard with drag-and-drop support and real-time processing updates.
*   **Clean Architecture**: Separation of concerns between Controllers, Services, and Models.

## 🏗️ Technical Stack
*   **Backend**: ASP.NET Core Web API (.NET 8)
*   **AI Engine**: Google Gemini API (Generative AI)
*   **Frontend**: Angular (Standalone Components)
*   **PDF Processing**: UglyToad.PdfPig

## 🚀 Getting Started

### Prerequisites
*   .NET 8 SDK
*   Node.js & Angular CLI (`npm install -g @angular/cli`)
*   Google Gemini API Key

### Backend Setup
1.  Open `DocumentIntelligenceAPI/appsettings.json`.
2.  Add your Gemini API Key in the `Gemini:ApiKey` section.
3.  Run the project: `dotnet run` (runs on http://localhost:5000).

### Frontend Setup
1.  Navigate to `DocumentIntelligenceAPI/frontend`.
2.  Install dependencies: `npm install`.
3.  Run the app: `npm start` (runs on http://localhost:4202).

## 🧩 Lab Phases
*   **Phase 1**: Project Initialization & Config.
*   **Phase 2**: File Upload API with size/type restrictions.
*   **Phase 3**: Gemini REST Integration & Prompt Engineering.
*   **Phase 4**: Data Validation & Confidence Scoring.
*   **Phase 5**: Async Job Status & Task implementation.
*   **Phase 6**: Batch/Multi-document support.
*   **Phase 7**: Final Pipeline Integration.

---
*Created for Hartford AI Training. Transform your business with Agentic AI.*
