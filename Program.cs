using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

namespace MyFirstMafAgent
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            await RunAgentAsync();
        }

        public static async Task RunAgentAsync()
        {
            var openAIKey = Resource.OPENAI_API_KEY;
            var openAIModelo = Resource.OPENAI_API_MODEL;

            var _agent = new OpenAIClient(openAIModelo)
                .GetChatClient(openAIModelo)
                .AsAIAgent(Resource.OPENAI_API_STRING_ASIAAGENT);

            var result = await _agent.RunAsync("Gerar um conteudo resumido sobre LGPD");
            Console.WriteLine(result);
        }

    }
}

