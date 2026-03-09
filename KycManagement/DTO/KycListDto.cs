using System.ComponentModel.DataAnnotations;

namespace KycManagement.DTO
{
    public class KycListDto
    {
        public int KycId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Only letters and spaces allowed")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Father Name is required")]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Only letters and spaces allowed")]
        public string FatherName { get; set; }

        [Required(ErrorMessage = "Mobile No is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile must be exactly 10 digits")]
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

        public string Status { get; set; }
        public string CreatedDate { get; set; }
    }
}