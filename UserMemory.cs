using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chatBotWpf
{
    internal class UserMemory
    { // Storing info about the user like name,the topic the user is most interested in and their lasttopic
        public string UserName { get; set; }
        public string FavouriteTopic { get; set; }
        public string LastTopic { get; set; }
    }
}
