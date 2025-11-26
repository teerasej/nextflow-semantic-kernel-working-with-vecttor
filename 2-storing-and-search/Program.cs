using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.Extensions.Configuration;

namespace SemanticKernelVectorDemo
{
    // Define a record model for storage
    public class TextRecord
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public ReadOnlyMemory<float> Embedding { get; set; }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            // Build configuration from appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // 1. Read Azure OpenAI config from appsettings.json
            string? endpoint = configuration["AZURE_OPENAI_ENDPOINT"];
            string? apiKey = configuration["AZURE_OPENAI_API_KEY"];
            string? deploymentName = configuration["AZURE_OPENAI_DEPLOYMENT_NAME"];
            
            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(deploymentName))
            {
                Console.WriteLine("Please set AZURE_OPENAI_ENDPOINT, AZURE_OPENAI_API_KEY, AZURE_OPENAI_DEPLOYMENT_NAME.");
                return;
            }

            // 2. Build kernel with embedding generator service
            var builder = Kernel.CreateBuilder();
            
#pragma warning disable SKEXP0010
            builder.AddAzureOpenAITextEmbeddingGeneration(
                deploymentName: deploymentName,
                endpoint: endpoint,
                apiKey: apiKey);
#pragma warning restore SKEXP0010

            var kernel = builder.Build();
            var embedService = kernel.GetRequiredService<ITextEmbeddingGenerationService>();

            // 3. Prepare texts to embed and store
            var texts = new List<TextRecord>
            {
                new TextRecord { Id = "1", Text = "The Semantic Kernel library simplifies building AI applications." },
                new TextRecord { Id = "2", Text = "Vector stores help with retrieving semantically similar content quickly." },
                new TextRecord { Id = "3", Text = "Azure OpenAI Service gives access to embeddings and large language models." }
            };

            Console.WriteLine("Generating embeddings for baseline texts...");
            foreach (var rec in texts)
            {
                var embeddings = await embedService.GenerateEmbeddingsAsync([rec.Text]);
                rec.Embedding = embeddings[0];
                Console.WriteLine($"  Id={rec.Id}, Text=\"{rec.Text.Substring(0, Math.Min(30, rec.Text.Length))}…\", " +
                                  $"Dim={rec.Embedding.Length}");
            }

            Console.WriteLine("Stored embeddings in memory collection.");

            // 5. Query part: user gives new text → embed → search
            string queryText = "How do I use vector embeddings for semantic search?";
            Console.WriteLine($"\nQuery text: \"{queryText}\"");

            var queryEmbeddings = await embedService.GenerateEmbeddingsAsync([queryText]);
            var queryEmbedding = queryEmbeddings[0];
            Console.WriteLine($"Generated query embedding, Dim={queryEmbedding.Length}");

            // Perform simple similarity search using cosine similarity
            double bestScore = -1;
            TextRecord? bestMatch = null;
            
            foreach (var rec in texts)
            {
                double similarity = CosineSimilarity(queryEmbedding, rec.Embedding);
                if (similarity > bestScore)
                {
                    bestScore = similarity;
                    bestMatch = rec;
                }
            }

            if (bestMatch != null)
            {
                Console.WriteLine($"Found best match: Id={bestMatch.Id}, Text=\"{bestMatch.Text}\"");
                Console.WriteLine($"Score: {bestScore:F4}");
            }

            Console.WriteLine("\nDemo complete.");
        }

        static double CosineSimilarity(ReadOnlyMemory<float> a, ReadOnlyMemory<float> b)
        {
            var spanA = a.Span;
            var spanB = b.Span;
            
            double dotProduct = 0;
            double normA = 0;
            double normB = 0;
            
            for (int i = 0; i < spanA.Length; i++)
            {
                dotProduct += spanA[i] * spanB[i];
                normA += spanA[i] * spanA[i];
                normB += spanB[i] * spanB[i];
            }
            
            return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB));
        }
    }
}
