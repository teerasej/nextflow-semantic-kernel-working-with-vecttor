# Semantic Kernel Vector Embeddings Workshop

This repository contains two progressive projects demonstrating how to work with vector embeddings using Microsoft Semantic Kernel and Azure OpenAI.

## Prerequisites

- .NET 10.0 SDK
- Azure OpenAI account with text-embedding-ada-002 deployment
- Visual Studio Code or Visual Studio 2022

## Configuration

Each project includes an `appsettings.json` file where you need to configure your Azure OpenAI credentials:

```json
{
  "AZURE_OPENAI_ENDPOINT": "https://your-resource.openai.azure.com/",
  "AZURE_OPENAI_API_KEY": "your-api-key",
  "AZURE_OPENAI_DEPLOYMENT_NAME": "text-embedding-ada-002"
}
```

## Projects

### 1. Create Vector Data (`1-create-vector-data/`)

**Goal:** Learn the fundamentals of generating vector embeddings from text using Azure OpenAI.

**Topics Covered:**
- Setting up Semantic Kernel with Azure OpenAI
- Configuring embedding generation services
- Using `IEmbeddingGenerator` interface
- Converting text to vector embeddings
- Understanding embedding dimensions and vector representations
- Working with the modern Semantic Kernel API

**Run the project:**
```bash
cd 1-create-vector-data
dotnet restore
dotnet build
dotnet run
```

**What you'll learn:**
This project demonstrates the basic workflow of generating embeddings. You'll see how a single text input is transformed into a high-dimensional vector (typically 1536 dimensions for text-embedding-ada-002) that captures semantic meaning.

---

### 2. Storing and Searching (`2-storing-and-search/`)

**Goal:** Build upon embedding generation to implement semantic search functionality.

**Topics Covered:**
- Creating data models for storing text with embeddings
- Batch processing multiple texts into embeddings
- Storing embeddings in-memory collections
- Implementing semantic search
- Calculating cosine similarity between vectors
- Finding semantically similar content based on query text
- Building a complete search workflow

**Run the project:**
```bash
cd 2-storing-and-search
dotnet restore
dotnet build
dotnet run
```

**What you'll learn:**
This project shows you how to create a complete semantic search system. You'll see how to:
1. Generate embeddings for a collection of texts
2. Store them with metadata (ID and original text)
3. Accept a user query and convert it to an embedding
4. Compare the query embedding with stored embeddings using cosine similarity
5. Return the most semantically similar result

The demo uses a simple cosine similarity algorithm to find matches, demonstrating the core concept of vector similarity search.

---

## Learning Path

It's recommended to go through the projects in order:

1. **Start with `1-create-vector-data`** to understand the basics of embedding generation
2. **Progress to `2-storing-and-search`** to see how embeddings enable semantic search

## Key Concepts

- **Embeddings**: Vector representations of text that capture semantic meaning
- **Vector Dimensions**: The size of the embedding vector (1536 for text-embedding-ada-002)
- **Cosine Similarity**: A measure of similarity between two vectors, ranging from -1 to 1
- **Semantic Search**: Finding content based on meaning rather than exact keyword matches

## Resources

- [Microsoft Semantic Kernel Documentation](https://learn.microsoft.com/en-us/semantic-kernel/)
- [Azure OpenAI Service](https://learn.microsoft.com/en-us/azure/ai-services/openai/)
- [Understanding Embeddings](https://platform.openai.com/docs/guides/embeddings)

## License

This project is for educational purposes.
