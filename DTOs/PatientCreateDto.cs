namespace HospitalAPI.DTOs
{
    public class PatientCreateDto
    {
        
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Disease { get; set; }
        public bool IsDischarged { get; set; }
    }
}
