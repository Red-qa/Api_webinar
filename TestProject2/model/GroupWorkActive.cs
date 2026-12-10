using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject2.model
{
    internal class GroupWorkActive
    {
        public GroupWorkActive(workgroups[] workgroups, string description, bool isWorkgroupTitleEditable, bool isAutoStart, int duration, bool isRecording, bool isPublic)
        {
            this.workgroups = workgroups;
            this.description = description;
            this.isWorkgroupTitleEditable = isWorkgroupTitleEditable;
            this.isAutoStart = isAutoStart;
            this.duration = duration;
            this.isRecording = isRecording;
            this.isPublic = isPublic;
        }

        public workgroups[] workgroups { get; set; }

        public string description { get; set; }
        public bool isWorkgroupTitleEditable { get; set; }
        public bool isAutoStart { get; set; }
        public int duration { get; set; }
        public bool isRecording { get; set; }
        public bool isPublic { get; set; }

        /*
          "id": 7258,
    "description": "",
    "duration": 900,
    "isPublic": true,
    "isRecording": false,
    "startedAt": "2026-02-09T16:34:29+03:00",
    "endedAt": null,
    "workgroups": []

    "isCreatedFromActivity": false,
    "isWorkgroupTitleEditable": true
          */
    }
}
