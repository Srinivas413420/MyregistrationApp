using System;

namespace CalendarWidgetDemo.Models
{
    public class CalendarEvent
    {
        public string Title { get; set; } = string.Empty;

        public DateTime Start { get; set; }
        public DateTime? End { get; set; }
    }
}
