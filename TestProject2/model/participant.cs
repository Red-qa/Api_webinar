using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject2.model
{
    internal class participant
    {
        public participant(int? id)
        {
            this.id = id;
        }

       

        [JsonConstructor]
        public participant(int? id, string email)
        {
            this.id = id;
            this.email = email;
        }

        public int? id { get; set; }
        public string email { get; set; }
      
    }

}
