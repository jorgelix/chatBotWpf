using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace chatBotWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ChatbotEngine chatbot;
        private UserMemory memory;
        private SpeechSynthesizer speech;

        public MainWindow()
        {
            InitializeComponent();

            memory = new UserMemory();
            chatbot = new ChatbotEngine(memory);
            speech = new SpeechSynthesizer();

            Loaded += MainWindow_Loaded;
            UserInput.KeyDown += UserInput_KeyDown;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            string greeting = "Hello! I am your Cybersecurity Awareness Chatbot. You can tell me your name, ask about passwords, scams, phishing, or privacy.";
            AppendMessage("Bot", greeting);
            Speak(greeting);
            StatusText.Text = "Staus:Chatbot online";
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessInput();
        }

        private void UserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessInput();
            }
        }

        private void ProcessInput()
        {
            string input = UserInput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter a message first.");
                return;
            }

            AppendMessage("You", input);

            string response = chatbot.GetResponse(input);
            AppendMessage("Bot", response);
            Speak(response);

            UserInput.Clear();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {

            ChatDisplay.Clear();
            StatusText.Text = "Status:cleared";
        }

        private void AppendMessage(string sender, string message)
        {
            ChatMessage chatMessage = new ChatMessage(string sender, string message);
            ChatDisplay.AppendText($"{sender}: {message}\n\n");
            ChatDisplay.ScrollToEnd();
        }

        private void Speak(string text)
        {
            try
            {
                speech.SpeakAsync(text);
            }
            catch
            {
                // Prevent crash if speech synthesis fails
            }
        }
        private void ProcessInput()
        {
            string input = UserInput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter a message first.");
                return;
            }
            StatusText.Text = "Status:Processing image...";

            AppendMessage("You", input);
            string response = chatbot.GetResponse(input);

            AppendMessage("Bot", response);
            Speak(response);
            StatusText.Text = "Status:Waiting for your next message....";

            UserInput.Clear();
            UserInput.Focus();
        }
    }