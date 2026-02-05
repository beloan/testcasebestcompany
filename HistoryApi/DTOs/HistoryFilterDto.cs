using System;

namespace HistoryApi.DTOs
{
    public class HistoryFilterDto
    {
        public string? Text { get; set; }
        public string? UserId { get; set; }
        public int? EventTypeId { get; set; }

        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}

