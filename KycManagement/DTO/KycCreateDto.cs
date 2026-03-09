using System.ComponentModel.DataAnnotations;

namespace KycManagement.DTO
{
    public class KycCreateDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be 3 to 50 characters")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Name must contain only letters and spaces")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Father Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Father Name must be 3 to 50 characters")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Father Name must contain only letters and spaces")]
        public string FatherName { get; set; }

        [Required(ErrorMessage = "Mobile No is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile No must be exactly 10 digits")]
        public string MobileNo { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Address must be at least 10 characters")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Proof Type is required")]
        [RegularExpression(@"^(Aadhar|PAN)$", ErrorMessage = "Proof Type must be Aadhar or PAN")]
        public string ProofType { get; set; }

        [Required(ErrorMessage = "Proof Number is required")]
        public string ProofNumber { get; set; }
    }
}