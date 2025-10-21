using System.ClientModel;
using System.ComponentModel;
using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using Spectre.Console;

// Display welcome banner
AnsiConsole.Write(
    new FigletText("Story Agent")
        .LeftJustified()
        .Color(Color.Blue));

AnsiConsole.MarkupLine("[bold yellow]Welcome to the AI Story Generator![/]");
AnsiConsole.WriteLine();

// Check for environment variable with better error handling
string? GITHUB_MODELS_TOKEN = Environment.GetEnvironmentVariable("GITHUB_MODELS_TOKEN");
if (string.IsNullOrEmpty(GITHUB_MODELS_TOKEN))
{
    AnsiConsole.MarkupLine("[bold red]Error:[/] Please set the GITHUB_MODELS_TOKEN environment variable.");
    return;
}

// Initialize with status indicator
AnsiConsole.Status()
    .Start("Initializing AI agents...", ctx =>
    {
        ctx.Spinner(Spinner.Known.Star);
        ctx.SpinnerStyle(Style.Parse("green"));

        Thread.Sleep(1000); // Brief pause for visual feedback
    });

IChatClient chatClient =
    new ChatClient(
            "gpt-4o-mini",
            new ApiKeyCredential(GITHUB_MODELS_TOKEN),
            new OpenAIClientOptions { Endpoint = new Uri("https://models.github.ai/inference") })
        .AsIChatClient();

Tools tools = new();

AIAgent writer = new ChatClientAgent(
    chatClient,
    new ChatClientAgentOptions
    {
        Name = "Writer",
        Instructions = "Write stories that are engaging and creative. You MUST use GetAuthor and GetTitle tools to generate a title and author name before writing the story.",
        ChatOptions = new ChatOptions
        {
            Tools = [
                AIFunctionFactory.Create(tools.GetAuthor),
                AIFunctionFactory.Create(tools.GetTitle)
            ]
        }
    });
writer = writer.AsBuilder()
    .Use(async (messages, thread, options, next, cancellationToken) =>
    {
        AnsiConsole.MarkupLine($"[blue]✍️ Writer agent is weaving magic...[/]");
        try { await next(messages, thread, options, cancellationToken); }
        finally { AnsiConsole.MarkupLine($"[green]🎉 Writer agent has finished weaving magic.[/]"); }
    })
    .Build();

AIAgent editor = new ChatClientAgent(
    chatClient,
    new ChatClientAgentOptions
    {
        Name = "Editor",
        Instructions = "Edit stories to be clear, concise, and free of grammatical errors. Make the story more engaging and enhance the plot.",
        ChatOptions = new ChatOptions
        {
            Tools = [
                AIFunctionFactory.Create(tools.FormatStory)
            ]
        }
    });
editor = editor.AsBuilder()
    .Use(async (messages, thread, options, next, cancellationToken) =>
    {
        AnsiConsole.MarkupLine($"[purple]💅 Editor agent is polishing brilliance...[/]");
        try { await next(messages, thread, options, cancellationToken); }
        finally { AnsiConsole.MarkupLine($"[green]🎉 Editor agent has finished[/]"); }
    })
    .Build();

Workflow workflow = AgentWorkflowBuilder
    .BuildSequential(writer, editor);

AIAgent workflowAgent = await workflow.AsAgentAsync();

AnsiConsole.MarkupLine("[green]✓[/] AI agents initialized successfully!");
AnsiConsole.WriteLine();

// Interactive input with validation
string userInput = AnsiConsole.Ask<string>("[bold cyan]What would you like the agent to write about?[/]");

while (string.IsNullOrWhiteSpace(userInput))
{
    userInput = AnsiConsole.Ask<string>("[bold red]Please provide a valid topic:[/]");
}

AnsiConsole.WriteLine();
AnsiConsole.MarkupLine($"[bold green]Topic:[/] {userInput}");
AnsiConsole.WriteLine();

// Generate story with indeterminate spinner
AgentRunResponse response = await AnsiConsole.Status()
    .StartAsync("[yellow]🎯 Launching creative engines...[/]", async ctx =>
    {
        ctx.Spinner(Spinner.Known.Aesthetic);
        ctx.SpinnerStyle(Style.Parse("yellow bold"));

        ctx.Status("[purple]✨ Agents are collaborating...[/]");
        ctx.Spinner(Spinner.Known.Star2);
        ctx.SpinnerStyle(Style.Parse("purple bold"));

        var result = await workflowAgent.RunAsync(userInput);
        //StreamingRun run = await InProcessExecution.StreamAsync(workflow, userInput);
        
        /*await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case ExecutorInvokedEvent invokedEvent:
                    ctx.Status($"[blue]🚀 {invokedEvent.ExecutorId} agent is working...[/]");
                    ctx.Spinner(Spinner.Known.Dots);
                    ctx.SpinnerStyle(Style.Parse("blue bold"));
                    break;
                case ExecutorCompletedEvent completedEvent:
                    ctx.Status($"[green]✅ {completedEvent.ExecutorId} agent has completed![/]");
                    break;
                default:
                    break;
            }
        }*/

        ctx.Status("[green]🎉 Masterpiece created![/]");
        await Task.Delay(500);

        return result;
    });

AnsiConsole.WriteLine();

// 🎊 SPECTACULAR COMPLETION ANIMATION 🎊
AnsiConsole.Status()
    .Start("[gold1]🌟 Preparing your masterpiece...[/]", ctx =>
    {
        ctx.Spinner(Spinner.Known.Star2);
        ctx.SpinnerStyle(Style.Parse("gold1 bold"));
        Thread.Sleep(1000);
    });

// Confetti animation!
AnsiConsole.WriteLine();
var confetti = new string[] { "🎉", "🎊", "✨", "🌟", "🎈", "🎆", "💫", "⭐" };
var random = new Random();

for (int i = 0; i < 3; i++)
{
    var line = new StringBuilder();
    for (int j = 0; j < 15; j++)
    {
        line.Append(confetti[random.Next(confetti.Length)] + " ");
    }
    AnsiConsole.MarkupLine($"[bold {new[] { "red", "yellow", "green", "blue", "magenta", "cyan" }[random.Next(6)]}]{line}[/]");
    Thread.Sleep(200);
}

AnsiConsole.WriteLine();

// Animated celebration message
AnsiConsole.Write(
    new FigletText("COMPLETE!")
        .Centered()
        .Color(Color.Gold1));

AnsiConsole.WriteLine();

// Display the result in a spectacular panel with gradient border
var storyPanel = new Panel(response.Text)
    .Header("[bold gold1]✨ Your Magnificent Story ✨[/]")
    .HeaderAlignment(Justify.Center)
    .Border(BoxBorder.Double)
    .BorderColor(Color.Gold1)
    .Padding(2, 1);

AnsiConsole.Write(storyPanel);

// Final celebration animation
AnsiConsole.WriteLine();
AnsiConsole.Status()
    .Start("[gold1]🎊 Celebrating your creativity! 🎊[/]", ctx =>
    {
        ctx.Spinner(Spinner.Known.Christmas);
        ctx.SpinnerStyle(Style.Parse("gold1 bold"));
        Thread.Sleep(2000);
    });

AnsiConsole.WriteLine();
var thankYouPanel = new Panel("[bold green]Thank you for using Story Agent![/]\n[dim yellow]✨ Every story is a new adventure ✨[/]")
    .BorderColor(Color.Green)
    .Padding(1, 0);
AnsiConsole.Write(Align.Center(thankYouPanel));

AnsiConsole.WriteLine();
AnsiConsole.MarkupLine("[bold cyan]Press any key to exit and dream of new stories...[/]");
Console.ReadKey();