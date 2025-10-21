using System.ClientModel;
using System.ComponentModel;
using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using Spectre.Console;

public class Tools
{
    IChatClient chatClient;
    public Tools()
    {
        string GITHUB_MODELS_TOKEN = Environment.GetEnvironmentVariable("GITHUB_MODELS_TOKEN") ?? throw new InvalidOperationException("Please set the GITHUB_MODELS_TOKEN environment variable.");

        chatClient =
            new ChatClient(
                    "gpt-4o-mini",
                    new ApiKeyCredential(GITHUB_MODELS_TOKEN),
                    new OpenAIClientOptions { Endpoint = new Uri("https://models.github.ai/inference") })
                .AsIChatClient();
    }

    // Define tools that the agent can use.
    [Description("Gets the title of the story.")]
    public async Task<string> GetTitle()
    {
        // NOTE: Avoid nested AnsiConsole.Status inside outer status/progress contexts.
        AnsiConsole.MarkupLine("[yellow]🎭 Generating story title...[/]");
        AIAgent titleAgent = new ChatClientAgent(
            chatClient,
            new ChatClientAgentOptions
            {
                Name = "TitleAgent",
                Instructions = "Generate a creative and engaging title for a story."
            });

        AgentRunResponse response = await titleAgent.RunAsync("Generate a creative and engaging title for a story.");
        return response.Text.Trim();
    }

    [Description("Gets the author of the story.")]
    public async Task<string> GetAuthor()
    {
        AnsiConsole.MarkupLine("[blue]🥸 Creating author profile...[/]");
        AIAgent authorAgent = new ChatClientAgent(
            chatClient,
            new ChatClientAgentOptions
            {
                Name = "AuthorAgent",
                Instructions = "Provide a fictional author's name for the story."
            });

        AgentRunResponse response = await authorAgent.RunAsync("Provide a fictional author's name for the story.");
        return response.Text.Trim();
    }

    [Description("Formats the story for display.")]
    public string FormatStory(string title, string author, string story)
    {
        AnsiConsole.MarkupLine("[cyan]📝 Formatting story for display...[/]");

        var formattedStory = new StringBuilder();
        formattedStory.AppendLine($"[bold gold1]Title:[/] {title}");
        formattedStory.AppendLine($"[bold gold1]Author:[/] {author}");
        formattedStory.AppendLine();
        formattedStory.AppendLine(story);

        return formattedStory.ToString();
    }
}