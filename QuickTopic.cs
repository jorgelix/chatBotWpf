using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chatBotWpf
{
    public class QuickTopic
    {
        public string Title { get; set;  }
        public string ExampleQuestion {  get; set; }

        public QuickTopic(string title, string exampleQuestion)
        {
            Title = title;
            ExampleQuestion = exampleQuestion;
        }

        public string DisplayTopic()
        {
            return $"{Title}:{ExampleQuestion}";
        }
    }
}
