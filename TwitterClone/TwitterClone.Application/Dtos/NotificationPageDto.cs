namespace TwitterClone.Application.Dtos
{
    public class NotificationPageDto
    {
        public required List<NotificationDto> Notifications { get; set; }
        public bool HasMore { get; set; }
    }
}
