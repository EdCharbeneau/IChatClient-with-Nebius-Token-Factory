using System;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Hosting;

namespace BasicChat;

public class ConsoleChatApp(IHostApplicationLifetime lifetime, IChatClient ai) : BackgroundService
{
    private static bool exitRequested = false;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        Console.CancelKeyPress += (sender, e) =>
        {
            Console.WriteLine("\nCtrl+C detected. Exiting gracefully...");
            e.Cancel = true; // Prevent the process from terminating.
            lifetime.StopApplication();
            exitRequested = true;
        };

        // Implement your first chat here
        List<ChatMessage> history = [];
        ChatMessage systemMessage = new(ChatRole.System, "You are an AI assistant that tries to answer the user's query.");
        history.Add(systemMessage);
        ChatResponse response = await ai.GetResponseAsync(history);

        while (stoppingToken.IsCancellationRequested == false)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Prompt > ");
            Console.ResetColor();
            string? userMessage = Console.ReadLine();
            if (userMessage == null || exitRequested)
                break;

            history.Add(new ChatMessage(ChatRole.User, userMessage));
            ChatResponse chatResponse = await ai.GetResponseAsync(history);
            history.AddMessages(chatResponse);
            foreach (var msg in chatResponse.Messages)
            {
                Console.WriteLine($"{msg.Role}: {msg.Text}");
            }
        }

    }
    
}