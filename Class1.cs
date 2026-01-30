using OpenAI;
using OpenAI.Chat;
using OpenAI.Assistants;
using System;
using System.Linq;
using System.Threading;

namespace ClassLibrary3
{
    public class MyAILibrary
    {
        // 🔑 Hard-coded API key (for class/local use)
        private readonly string _apiKey = "Insert_key";

#pragma warning disable OPENAI001
        private const string ChatModel = "gpt-4o";

        public MyAILibrary()
        {
        }

        // 1) Text Generation
        public string GenerateText(string prompt)
        {
            ChatClient client = new(model: ChatModel, apiKey: _apiKey);
            ChatCompletion completion = client.CompleteChat(prompt);
            return completion.Content[0].Text;
        }

        // 2) Assistant Agent
        public string RunAgent(string instructions, string userMessage)
        {
            AssistantClient client = new(apiKey: _apiKey);

            Assistant assistant = client.CreateAssistant(
                ChatModel,
                new AssistantCreationOptions
                {
                    Instructions = instructions
                }
            );

            ThreadCreationOptions threadOptions = new()
            {
                InitialMessages = { userMessage }
            };

            ThreadRun run = client.CreateThreadAndRun(assistant.Id, threadOptions);

            do
            {
                Thread.Sleep(TimeSpan.FromSeconds(1));
                run = client.GetRun(run.ThreadId, run.Id);
            }
            while (!run.Status.IsTerminal);

            if (run.Status != RunStatus.Completed)
                return $"Run ended with status: {run.Status}";

            var messages = client.GetMessages(
                run.ThreadId,
                new MessageCollectionOptions
                {
                    Order = MessageCollectionOrder.Ascending
                }
            );

            string lastAssistant = messages
                .Where(m => m.Role == MessageRole.Assistant)
                .SelectMany(m => m.Content)
                .Select(c => c.Text)
                .LastOrDefault(t => !string.IsNullOrWhiteSpace(t));

            return lastAssistant ?? "(No assistant text returned.)";
        }
    }
}
