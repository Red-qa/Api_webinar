using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject2.model
{
    internal class group_work_sample
    {
        public group_work_sample(workgroup[] workgroups, string description, bool isWorkgroupTitleEditable, bool isAutoStart, int duration, bool isRecording, bool isPublic)
        {
            this.workgroups = workgroups;
            this.description = description;
            this.isWorkgroupTitleEditable = isWorkgroupTitleEditable;
            this.isAutoStart = isAutoStart;
            this.duration = duration;
            this.isRecording = isRecording;
            this.isPublic = isPublic;
        }

        public workgroup[] workgroups { get; set; }

        public string description { get; set; }
        public bool isWorkgroupTitleEditable { get; set; }
        public bool isAutoStart { get; set; }
        public int duration { get; set; }
        public bool isRecording { get; set; }
        public bool isPublic { get; set; }


    }
}
