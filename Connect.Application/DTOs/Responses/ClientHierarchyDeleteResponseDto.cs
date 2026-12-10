namespace Connect.Application.DTOs.Responses
{
    public class ClientHierarchyDeleteResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime? TermDate { get; set; }
        public int UpdatedBy { get; set; }
    }


}
