using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject2.model
{
    internal class workgroups
    {

        [JsonConstructor]
        public workgroups(string title, int[] participantIds, int id, int groupWorkId, string description, int lecturerStageId, int chatRoomId, string helpRequestedAt, object attachments)
        {
            this.title = title;
            this.participantIds = participantIds;
            this.id = id;
            this.groupWorkId = groupWorkId;
            this.description = description;
            this.lecturerStageId = lecturerStageId;
            this.chatRoomId = chatRoomId;
            this.helpRequestedAt = helpRequestedAt;
            this.attachments = attachments;

            for (int i = 0; i < participantIds.Length-1; i++) {

                participants = new participant[participantIds.Length - 1];
                participants[i]=new participant(participantIds[i]);
            }
        }

        public workgroups(string title, int[] participantIds, int id)
        {
            this.title = title;
            this.participantIds = participantIds;
            this.id = id;
            
        }

        public workgroups(string title, participant[] participants, int id, int groupWorkId, string description, int lecturerStageId, int chatRoomId, string helpRequestedAt, object attachments)
        {
            this.title = title;
            this.participants = participants;
            this.id = id;
            this.groupWorkId = groupWorkId;
            this.description = description;
            this.lecturerStageId = lecturerStageId;
            this.chatRoomId = chatRoomId;
            this.helpRequestedAt = helpRequestedAt;
            this.attachments = attachments;
        }

        public int[] participantIds { get; set; }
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
