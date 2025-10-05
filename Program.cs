// Program.cs
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace AgentAsFunctionToolDemo
{
    internal class Program
    {
        // Function tool the weather agent will expose
        [Description("Get the weather for a given location.")]
        private static string GetWeather(
            [Description("The location to get the weather for.")] string location)
            => $"The weather in {location} is cloudy with a high of 15°C.";

        private static async Task Main()
        {
            try
            {
                // 1) Create the weather agent that uses the C# function tool
                AIAgent weatherAgent = new AzureOpenAIClient(
                        new Uri("https://myaiserviceluiscoco.openai.azure.com"),
                        new AzureCliCredential())
                    .GetChatClient("gpt-4o-mini")
                    .CreateAIAgent(
                        instructions: "You answer questions about the weather.",
                        name: "WeatherAgent",
                        description: "An agent that answers questions about the weather.",
                        tools: [AIFunctionFactory.Create(GetWeather)]
                    );

                // 2) Create the main agent and pass the weatherAgent as a function tool
                AIAgent agent = new AzureOpenAIClient(
                        new Uri("https://myaiserviceluiscoco.openai.azure.com"),
                        new AzureCliCredential())
                    .GetChatClient("gpt-4o-mini")
                    .CreateAIAgent(
                        instructions: "You are a helpful assistant who responds in French.",
                        tools: [weatherAgent.AsAIFunction()]
                    );

                // 3) Invoke the main agent (it may call the weather agent as a tool)
                Console.WriteLine(await agent.RunAsync("What is the weather like in Amsterdam?"));
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n!!! Error:");
                Console.WriteLine(ex);
            }

            Console.WriteLine("\nDone. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
