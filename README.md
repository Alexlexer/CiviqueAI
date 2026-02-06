# CiviqueAI 🇫🇷

An AI-powered web application to help candidates prepare for the **French Naturalization Interview** (Entretien d'assimilation).
The app adheres to the official "Livret du Citoyen" and simulates a real exam environment using a **Local LLM** (Mistral/Qwen) so your data stays private and free.

## 🚀 Features

- **Realistic Examiner Personas**: innovative prompting ensures the AI acts like a strict but fair Prefecture agent.
- **Speech & Text Mode**: Answer questions via microphone (WebSpeech API) or typing.
- **Real-time Feedback**: Detailed correction of your answers with improvements.
- **Local AI**: Runs entirely offline using LM Studio (Zero cost, high privacy).
- **Themes Covered**: History, Geography, Republic Values, Institutions, Culture.

## 🛠️ Technology Stack

- **Frontend**: React (Vite), TypeScript, Tailwind CSS.
- **Backend**: .NET 8.0 Web API (C#).
- **AI**: LM Studio (Local Inference Server).

## 📋 Prerequisites

1.  **Node.js** (v18 or higher)
2.  **.NET 8.0 SDK**
3.  **LM Studio** (Installed and running)
    *   *Recommended Models*: `Mistral 7B Instruct v0.3` or `Qwen 2.5 7B`.
    *   *Configuration*:
        *   Load the model in LM Studio.
        *   Start the **Local Server** on port `1234` (Default).
        *   Ensure "Cross-Origin-Resource-Sharing (CORS)" is enabled (usually default).

## 🏃‍♂️ Quick Start (Windows)

We have included a PowerShell script to start everything at once.

1.  Open **LM Studio** and start the Server (Port `1234`).
2.  Run the start script:

```powershell
.\start-project.ps1
```

This will launch the .NET Backend and the React Frontend in separate windows.

## 🔧 Manual Setup

If you prefer to run components manually:

### 1. Backend (.NET API)

```bash
cd CiviqueAI.API
dotnet run
# Server will start at http://localhost:5096
```

### 2. Frontend (React)

```bash
cd civique-ai-client
npm install
npm run dev
# App will run at http://localhost:5173 (or 5174)
```

## ⚠️ Common Troubleshooting

- **"Connection Refused" / AI Error**:
    - Ensure LM Studio is actually **running the server** (Green bar at the bottom/right).
    - Check if the port is `1234`.
- **CORS Errors**:
    - The backend allows ports `5173` and `5174`. If Vite starts on `5175`, you must add it to `Program.cs`.
