🚀 Enterprise AI Workflow & Knowledge Copilot

A production-oriented .NET 8 Generative AI system implementing:

Clean Architecture

Agent-based orchestration

Embedding-based RAG

Cost-aware execution

Cache optimization

Modern interactive UI

Designed to demonstrate enterprise-ready GenAI backend architecture.

🏗 Architecture Overview

The system strictly follows Clean Architecture with controlled dependency flow.

UI (Razor)
   ↓
API Controller
   ↓
Use Case (Application Layer)
   ↓
Agent Factory (Strategy Resolution)
   ↓
RAG Retrieval (Embedding + Similarity Search)
   ↓
LLM Abstraction (ILLMService)
   ↓
OpenAI SDK (Infrastructure)

Key principle:
Application does NOT depend on Infrastructure.
All external providers are abstracted.

📦 Solution Structure
EnterpriseAI.Domain
EnterpriseAI.Application
EnterpriseAI.Infrastructure
EnterpriseAI.Api
🔹 Domain Layer

Contains core business concepts:
TokenUsage (value object)
Enums (AgentType)
Knowledge document entity
No external dependencies
Pure business layer.

🔹 Application Layer
Orchestration logic only.

Contains:
AskCopilotUseCase
Interfaces:
ILLMService
IRagService
ICacheService
IAgentFactory
Agent abstractions
Clean dependency inversion

No OpenAI references here.

🔹 Infrastructure Layer
Implements all external services:
OpenAI chat integration
Embedding generation
Cosine similarity calculation

In-memory vector store
In-memory caching
Agent implementations
Cost-ready configuration binding
Replaceable components:
Cache → Redis
RAG store → Azure AI Search / Vector DB
OpenAI → Azure OpenAI

🔹 API Layer

Thin REST controller
Cost calculation
DTO mapping
Exception handling middleware
Swagger support
Razor UI integration
🧠 Core Features
1️⃣ Clean Architecture

Strict separation of concerns
Dependency inversion applied
Provider abstraction through interfaces
Layered modular design
2️⃣ Agent-Based Orchestration
Uses Factory Pattern to resolve agent at runtime.

Example agents:
DefaultAgent
RiskAnalysisAgent
SummarizationAgent
Each agent encapsulates:
Prompt structure
Context injection strategy
Domain-specific reasoning behavior
Open/Closed Principle applied.

**3️⃣ Embedding-Based RAG (Real Implementation)**
Uses text-embedding-3-small
Embeds internal knowledge documents
Performs cosine similarity search
Retrieves Top-K relevant context
Injects context into final LLM prompt
Production extension ready:
Replace in-memory embeddings with vector database

**4️⃣ LLM Abstraction Layer**
ILLMService ensures:
OpenAI provider independence
Easy switch to Azure OpenAI
Model configuration via settings
Testability
Currently configured model:
gpt-4o-mini

**5️⃣ Cost Awareness**
Captures prompt and completion tokens
Calculates estimated cost based on pricing config
Returns cost in API response
Zero cost for cache hits
Demonstrates FinOps-ready AI governance capability.

**6️⃣ Intelligent Caching**
In-memory cache implementation
Prevents duplicate LLM calls
Reduces cost and latency
Exposes FromCache flag in response
Replaceable with Redis

**7️⃣ Modern UI (Razor + Bootstrap)**
Features:
Animated gradient background
Glassmorphism layout
Agent selection dropdown
Async API integration
Loading spinner
Token visibility
Cost display
Cache status badge
Thin presentation layer — no business logic.

⚙ **Technology Stack**
.NET 8
ASP.NET Core Web API
Razor Views
OpenAI .NET SDK
GPT-4o-mini
text-embedding-3-small
Microsoft.Extensions.Caching.Memory

Bootstrap 5

Clean Architecture

Factory Pattern

SOLID Principles

**🧪 Sample API Request**
POST /api/copilot
{
  "query": "Analyze risks in AI cost management.",
  "agentType": 1
}
🧾 Sample API Response
{
  "response": "...",
  "promptTokens": 120,
  "completionTokens": 200,
  "totalTokens": 320,
  "estimatedCost": 0.000162,
  "fromCache": false
}

Second identical request:

{
  "estimatedCost": 0,
  "fromCache": true
}
🔐** Production Considerations**
Async/await throughout
CancellationToken support
Structured logging
Global exception middleware
Config-driven model pricing
Dependency Injection everywhere

🚀 **Extensibility Roadmap**

Designed for enterprise scalability:
Replace InMemory cache → Redis
Replace in-memory RAG → Azure AI Search
Switch OpenAI → Azure OpenAI
Add Semantic Kernel orchestration
Add multi-agent planning
Add telemetry (App Insights)
Add guardrails / moderation
Add streaming responses


**Clean Architecture:**
Open/Closed Principle
Dependency Inversion Principle
Separation of Concerns
Factory Pattern
Strategy Pattern (Agents)
Async-first design

💡 Why This Project Matters

This system demonstrates how to build a:

Scalable,Cost-aware,Cloud-ready,Enterprise-grade,Extensible GenAI backend

Not a demo - but a structured production foundation.

Demo : ![EnterpriseAIWorkflowCopilot-GoogleChrome2026-02-2818-51-21-ezgif com-video-to-gif-converter](https://github.com/user-attachments/assets/8757ec3b-a9ef-486e-874a-f124a30f89a9)


👨‍💻 Author
Prasanth A
Enterprise AI & GenAI Engineer
.NET | RAG | LLM | Azure | Agentic AI
