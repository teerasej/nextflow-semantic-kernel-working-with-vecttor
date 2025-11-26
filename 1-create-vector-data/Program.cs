using System;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;


namespace EmbeddingDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Build configuration from appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Read configuration from appsettings.json
            string? endpoint = configuration["AZURE_OPENAI_ENDPOINT"];
            string? apiKey = configuration["AZURE_OPENAI_API_KEY"];
            string? deploymentName = configuration["AZURE_OPENAI_DEPLOYMENT_NAME"];
            
            if (string.IsNullOrWhiteSpace(endpoint) ||
                string.IsNullOrWhiteSpace(apiKey) ||
                string.IsNullOrWhiteSpace(deploymentName))
            {
                Console.WriteLine("Please set AZURE_OPENAI_ENDPOINT, AZURE_OPENAI_API_KEY and AZURE_OPENAI_DEPLOYMENT_NAME environment variables.");
                return;
            }

            // Build kernel with embedding generator using modern API
            var builder = Kernel.CreateBuilder();
            
#pragma warning disable SKEXP0010
            builder.AddAzureOpenAIEmbeddingGenerator(
                deploymentName: deploymentName,
                endpoint: endpoint,
                apiKey: apiKey);
#pragma warning restore SKEXP0010

            var kernel = builder.Build();

            // Get the embedding generation service using the new IEmbeddingGenerator interface
            var embeddingGenerator = kernel.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();

            // The text we want to embed
            string inputText = "Semantic Kernel is a library that simplifies building AI applications with embeddings, vectors and retrieval.";

            Console.WriteLine($"Input text: {inputText}");
            Console.WriteLine();

            // Generate the embedding
            var embedding = await embeddingGenerator.GenerateAsync(inputText);

            // Print out some of the embedding dimensions
            Console.WriteLine($"Embedding dimension count : {embedding.Vector.Length}");
            Console.WriteLine("First 10 embedding values: ");
            for (int i = 0; i < Math.Min(10, embedding.Vector.Length); i++)
            {
                Console.WriteLine($"  [{i}] = {embedding.Vector.Span[i]:F6}");
            }

            Console.WriteLine();
            Console.WriteLine("… (rest of embedding omitted)");
        }
    }
}