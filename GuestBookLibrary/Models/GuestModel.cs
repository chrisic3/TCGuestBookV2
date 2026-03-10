using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuestBookLibrary.Models
{
    public class GuestModel
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string MessageToHost { get; private set; }

        public GuestModel(string firstName, string lastName, string messageToHost)
        {
            FirstName = firstName;
            LastName = lastName;
            MessageToHost = messageToHost;
        }

        public string GuestInfo
        {
            get
            {
                return $"{FirstName} {LastName}: {MessageToHost}";
            }
        }
    }
}
