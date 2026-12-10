using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject2.model
{
    internal class workgroup
    {
        [JsonConstructor]
        public workgroup(string title, participant[] participants)
        {
            this.title = title;
            this.participants = participants;
        }

        public workgroup(string title, participant[] participants, int id)
        {
            this.title = title;
            this.participants = participants;
            this.id = id;
        }

        public string title { get; set; }
        public participant[] participants { get; set; }

        public int id { get; set; }

        public int groupWorkId { get; set; }

        public string description { get; set; }

        public int lecturerStageId { get; set; }

        public int chatRoomId { get; set; }

        public string helpRequestedAt { get; set; }

        public object attachments { get; set; }

        /*
        "id": 17112,
            "groupWorkId": 7258,
            "title": "Новая группа 1",
            "description": null,
            "lecturerStageId": 17112,
            "chatRoomId": 17378,
            "helpRequestedAt": null,
            "participantIds": [
                2406408
            ],
            "attachments": []
        */
    }
}
