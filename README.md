# 🛡️ FinGuard: AI-Powered Audit Copilot

FinGuard is an enterprise-grade, two-tier (L1/L2) Fraud Detection and Anti-Money Laundering (AML) system built for modern banking operations. It leverages **Agentic AI** to autonomously audit financial transactions in real-time.

Unlike standard applications, FinGuard features a **Hybrid AI Architecture**, allowing operators to seamlessly switch between **Cloud LLM (Google Gemini)** and **Local LLM (Ollama)** based on data privacy requirements and operational needs.

## ✨ Key Features & Architecture

* **Clean Architecture:** Strictly decoupled layers (Domain, Application, Infrastructure, WebApi) for maximum scalability and maintainability.
* **Hybrid AI Engine:**
  * ☁️ **Cloud Mode:** Integrates with Google Gemini v1beta via direct REST HTTP clients (bypassing unstable SDKs for maximum reliability).
  * 🖥️ **Local Mode:** Connects to local Ollama instances (e.g., Llama 3, Phi-3) for zero-data-leakage environments and VIP customer data processing.
* **Asynchronous Background Worker:** A dedicated `.NET Hosted Service` continuously sweeps pending transactions and feeds them to the AI agent without blocking the main API thread.
* **Alert Triage & Case Management (L1/L2):** * Real-time UI for flagging suspicious activities.
  * Operational actions: `Clear (False Positive)`, `Reject/Refund`, `Freeze Account`, and `Escalate to L2 (Detailed Investigation)`.
* **Advanced Prompt Engineering:** The AI is strictly instructed to differentiate between legitimate commercial payments and suspicious individual transfers, reducing false positives.

## 🛠️ Tech Stack

* **Backend:** .NET 8 (C#), Entity Framework Core, PostgreSQL, JWT Authentication
* **Frontend:** Next.js (React), Tailwind CSS, Lucide Icons, Axios
* **AI & Machine Learning:** Google Generative AI (Gemini), Ollama (Local LLM)

## 🚀 Getting Started

Follow these steps to run the project locally.

### Prerequisites
* [.NET 8 SDK](https://dotnet.microsoft.com/download)
* [Node.js](https://nodejs.org/) (v18 or higher)
* [PostgreSQL](https://www.postgresql.org/)
* *(Optional)* [Ollama](https://ollama.com/) installed locally for Offline AI testing.

### 1. Backend Setup (.NET Web API)

1. Navigate to the backend directory:
   ```bash
   cd FinGuard.WebApi
   
2. Configure your database and AI keys in appsettings.json:
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=FinGuardDb;Username=postgres;Password=yourpassword"
},
"AiSettings": {
  "GeminiApiKey": "YOUR_GOOGLE_GEMINI_API_KEY"
}

3. Apply Entity Framework Migrations to create the database:
   dotnet ef database update

4. Run the API:
   dotnet run

### 2. Frontend Setup (Next.js)

1. Open a new terminal and navigate to the UI directory:
   cd FinGuard-UI

2. Install the required NPM packages:
   npm install

3. Start the Next.js development server:
   npm run dev
   
4. Open your browser and navigate to http://localhost:3000

🤖 Testing the Local AI (Ollama)
To test the offline capability of the AI Copilot:

Install Ollama and run a model via terminal: ollama run llama3 (or phi3).

Log into the FinGuard Admin Panel.

Click the "Cloud AI / Local AI" toggle in the header.

Process a new transaction and watch the local LLM audit it in real-time.

Developed as a showcase for advanced AI integration and clean software architecture.













   
