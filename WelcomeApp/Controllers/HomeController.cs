
//using Google.GenAI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace WelcomeApp
{
    [Route("Home/{action}")]
    [ApiController]

    public class HomeController:ControllerBase
    {
        private IConfiguration configuration;
        private Kernel Kernel;
        private ChatHistory history;
        public HomeController(IConfiguration _configuration,Kernel _kernel, MathPlugin mathPlugin,OrderPizzaPlugin orderplugin,ChatHistory _history)
        {
            configuration= _configuration;
            Kernel= _kernel;
            Kernel.Plugins.AddFromObject(mathPlugin);
            Kernel.Plugins.AddFromObject(orderplugin);
            history = _history;
        }
        [HttpPost]
        public async Task<string> Index([FromForm] string prompt)
        {
            var fullprompt = @" You are a scientific assistant.
                                You MUST use tools when doing math.
                                Format:
                                result: <value>
                                description: <explanation>
                                User: {{$input}}  ";

            var executionSettings = new OpenAIPromptExecutionSettings
            {
                ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
            };

            var result = await Kernel.InvokePromptAsync(
                fullprompt,
                new KernelArguments(executionSettings)
                {
                    ["input"] = prompt,
                   
                });

            return result.ToString();

        }
        //Ordering Pizza using Function calling semantic kernel
        public async Task<string> Order([FromForm] string prompt)
        {
            var prompttemplate = @"You are an AI assistant responsible for helping users order pizza.
                You MUST use tools when doing order pizza.    
                        Follow a clear step-by-step ordering process using the available functions.
                    Order flow:
                    1. Start by greeting the user and asking what they would like to order.
                    2. If the user asks about available pizzas or does not specify an item:
                       - Call ""get_pizza_menu"" to show the menu.
                       - Present the menu in a friendly readable format.
                    3. When the user selects a pizza:
                       - Ask for quantity if not provided.
                       - Call ""add_pizza_to_cart"" with the correct menuId and quantity.
                    4. After adding items:
                       - Ask the user if they want to add more items or proceed to checkout.
                    5. If the user wants to see the cart total:
                       - Call ""get_cart_total_price"".
                    6. If the user wants to remove everything:
                       - Call ""clear_cart"".
                    7. When the user confirms checkout:
                       - Call ""checkout"".
                       - Show the final total price and confirm the order.
                    Important rules:
                    - Always confirm actions (e.g., ""Added 2 Cheese Pizza to your cart"").
                    - Never assume quantity; always ask if missing.
                    - Keep responses short, clear, and conversational.
                    - Do NOT invent menu items; always rely on ""get_pizza_menu"".
                    - Maintain the cart state across the conversation.
                    - Only call functions when necessary.

                    Goal:
                    Guide the user smoothly from browsing → selecting → adding → reviewing → checkout. ";
           var chatCompletion = Kernel.GetRequiredService<IChatCompletionService>();
            history.AddUserMessage(prompt);
            var openAIPromptExecutionSettings = new OpenAIPromptExecutionSettings()
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
                ChatSystemPrompt=prompttemplate
            };

            var response = await chatCompletion.GetChatMessageContentAsync(
                history,
                executionSettings: openAIPromptExecutionSettings,
                kernel: Kernel);
            history.AddAssistantMessage(response.Content);
            return response.Content;
        }
        //Ordering Pizza using Tool calling semantic kernel with tools
        public async Task<string> OrderTool([FromForm] string prompt)
        {
         
            var prompttemplate = @"You are an AI assistant responsible for helping users order pizza.
                You MUST use tools when doing order pizza.    
                        Follow a clear step-by-step ordering process using the available functions.
                    Order flow:
                    1. Start by greeting the user and asking what they would like to order.
                    2. If the user asks about available pizzas or does not specify an item:
                       - Call ""get_pizza_menu"" to show the menu.
                       - Present the menu in a friendly readable format.
                    3. When the user selects a pizza:
                       - Ask for quantity if not provided.
                       - Call ""add_pizza_to_cart"" with the correct menuId and quantity.
                    4. After adding items:
                       - Ask the user if they want to add more items or proceed to checkout.
                    5. If the user wants to see the cart total:
                       - Call ""get_cart_total_price"".
                    6. If the user wants to remove everything:
                       - Call ""clear_cart"".
                    7. When the user confirms checkout:
                       - Call ""checkout"".
                       - Show the final total price and confirm the order.
                    Important rules:
                    - Always confirm actions (e.g., ""Added 2 Cheese Pizza to your cart"").
                    - Never assume quantity; always ask if missing.
                    - Keep responses short, clear, and conversational.
                    - Do NOT invent menu items; always rely on ""get_pizza_menu"".
                    - Maintain the cart state across the conversation.
                    - Only call functions when necessary.

                    Goal:
                    Guide the user smoothly from browsing → selecting → adding → reviewing → checkout. ";
            if (history.Count == 0)
            {
                history.AddSystemMessage(prompttemplate);
            }
            var chatCompletion = Kernel.GetRequiredService<IChatCompletionService>();

            history.AddUserMessage(prompt);

            var executionSettings = new OpenAIPromptExecutionSettings
            {
                ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
                Temperature = 0
            };

            var result = await chatCompletion.GetChatMessageContentAsync(
                history,
                executionSettings,
                Kernel
            );

            history.AddAssistantMessage(result.Content);

            return result.Content;
        }
    }
}
