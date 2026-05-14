using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


// This is the brain of the chatbot.
// It handles keyword recognition, random responses,
// sentiment detection, memory recall and delegates.
namespace chatBotWpf
{
    public class ChatBotEngine
    {
        private Random random = new Random();

        private UserMemory memory;

        private Dictionary<string, List<string>> keywordResponses;

        public delegate string ResponseFormatter(string topic, string response);

        private ResponseFormatter formatter;

        public ChatBotEngine(UserMemory userMemory)
        {
            memory = userMemory;

            
            formatter = FormatResponse;

            // Set up the dictionary with keywords and their possible responses
            keywordResponses = new Dictionary<string, List<string>>()
            {
                {
                    "password",
                    new List<string>()
                    {
                        "Use strong, unique passwords for every account.",
                        "Avoid using personal details like your birth date in passwords.",
                        "Use a password manager to help store secure passwords."
                    }
                },
                {
                    "scam",
                    new List<string>()
                    {
                        "Be cautious of urgent requests for money or private information.",
                        "Scammers often pretend to be trusted institutions.",
                        "Always verify suspicious messages before taking action."
                    }
                },
                {
                    "privacy",
                    new List<string>()
                    {
                        "Check the privacy settings on your accounts regularly.",
                        "Avoid sharing too much personal information online.",
                        "Enable two-factor authentication to improve your privacy."
                    }
                },
                {
                    "phishing",
                    new List<string>()
                    {
                        "Do not click on suspicious links in emails or text messages.",
                        "Check the sender's address carefully before trusting an email.",
                        "Phishing messages often create panic or urgency to trick users."
                    }
                }
            };
        }

        // its the receiver of  user input and  which also returns the correct response
        public string GetResponse(string input)
        {
            // Handle empty input
            if (string.IsNullOrWhiteSpace(input))
                return "Please type a message so I can help you.";

            
            string lowerInput = input.ToLower();


            memory.UserName = input.Substring(11).Trim();
            string loginTime = DateTime.Now.ToString("HH:mm");
            return $"Nice to meet you, {memory.UserName}! You joined at {loginTime}. How can I help you stay safe online today?";


            if (lowerInput.Contains("i'm interested in") || lowerInput.Contains("i am interested in"))
            {
                if (lowerInput.Contains("privacy"))
                {
                    memory.FavouriteTopic = "privacy";
                    memory.LastTopic = "privacy";
                    return "Great! I will remember that you are interested in privacy. It is crucial for staying safe online." + "\n\n" + GetSuggestions(); ;
                }
                else if (lowerInput.Contains("password"))
                {
                    memory.FavouriteTopic = "password";
                    memory.LastTopic = "password";
                    return "Great! I will remember that you are interested in password safety." + "\n\n" + GetSuggestions(); ;
                }
                else if (lowerInput.Contains("scam"))
                {
                    memory.FavouriteTopic = "scam";
                    memory.LastTopic = "scam";
                    return "Great! I will remember that you are interested in scam prevention." + "\n\n" + GetSuggestions(); ;
                }
                else if (lowerInput.Contains("phishing"))
                {
                    memory.FavouriteTopic = "phishing";
                    memory.LastTopic = "phishing";
                    return "Great! I will remember that you are interested in phishing awareness." + "\n\n" + GetSuggestions(); ;
                }
            }
  
            if (lowerInput.Contains("tell me more") || lowerInput.Contains("explain more") || lowerInput.Contains("another tip"))
            {
                // Check if we remember the last topic
                if (!string.IsNullOrEmpty(memory.LastTopic) && keywordResponses.ContainsKey(memory.LastTopic))
                {
                    return "Here is another tip about " + memory.LastTopic + ": " + GetRandomResponse(memory.LastTopic);
                }
                else
                {
                    return "Please tell me which topic you want to know more about - password, privacy, scam or phishing.";
                }
            }

            //  Detect sentiment before checking keywords
            
            string sentimentPrefix = DetectSentiment(lowerInput);

            // Handle help request
            if (lowerInput.Contains("help"))
            {
                return  GetSuggestions(); ;
            }

            // Check keywords in the dictionary
            foreach (var keyword in keywordResponses.Keys)
            {
                if (lowerInput.Contains(keyword))
                {
                    
                    memory.LastTopic = keyword;

                    
                    if (string.IsNullOrEmpty(memory.FavouriteTopic))
                        memory.FavouriteTopic = keyword;

                    // Get a random response for this keyword
                    string response = GetRandomResponse(keyword);

                    
                    string formattedResponse = formatter(keyword, response);

                    
                    return sentimentPrefix + formattedResponse + "\n\n" + GetSuggestions();
                }
            }

            //  Memory recall - user asks what the bot remembers
            if (lowerInput.Contains("what do you remember about me"))
            {
                string name = string.IsNullOrEmpty(memory.UserName) ? "I do not know your name yet" : $"Your name is {memory.UserName}";
                string topic = string.IsNullOrEmpty(memory.FavouriteTopic) ? "I do not know your favourite topic yet" : $"your favourite topic is {memory.FavouriteTopic}";
                return $"{name}, and {topic}." + "\n\n" + GetSuggestions();
            }

            
            if (lowerInput.Contains("who am i"))
            {
                if (!string.IsNullOrEmpty(memory.UserName))
                    return $"You are {memory.UserName}.";
                else
                    return "I do not know your name yet. You can tell me by saying: My name is ...";
            }

            //   response for unrecognised inputs
            return "I am not sure I understand. Can you try rephrasing? " + GetSuggestions();
        }

        // Picks a random response from the list for a given keyword
        private string GetRandomResponse(string keyword)
        {
            List<string> responses = keywordResponses[keyword];
            // random.Next(responses.Count) picks a number between 0 and the list size
            int index = random.Next(responses.Count);
            return responses[index];
        }

        // Detects the user's sentiment and returns an empathetic prefix
        private string DetectSentiment(string input)
        {
            if (input.Contains("worried"))
                return "It is completely understandable to feel worried. ";
            if (input.Contains("frustrated"))
                return "I understand that this can feel frustrating. ";
            if (input.Contains("curious"))
                return "That is great curiosity! ";
            if (input.Contains("confused"))
                return "That is okay, let me explain it more simply. ";
            if (input.Contains("scared"))
                return "There is no need to be scared, I am here to help. ";

            // No sentiment detected then  return empty string
            return "";
        }

        // Returns a suggestion prompt after every response
        private string GetSuggestions()
        {
            return "You can ask me about: passwords, phishing, scams, privacy, browsing, or malware. " +
                   "You can also say 'tell me more' for another tip, or 'what do you remember about me'.";
        }



        private string FormatResponse(string topic, string response)
        {
            // If we know the user's name and favourite topic then personalise the response
            if (!string.IsNullOrEmpty(memory.UserName) && !string.IsNullOrEmpty(memory.FavouriteTopic))
            {
                return $"{memory.UserName}, since you are interested in {memory.FavouriteTopic}, here is a tip: {response}";
            }

            
            return response;
        }
    }
}
   