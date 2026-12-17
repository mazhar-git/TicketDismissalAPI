using System.ComponentModel.DataAnnotations;

namespace TicketDismissalAPI.DTO.Portal
{
    // ---- States ----
    public class PortalStateDto
    {
        public int stateId { get; set; }
        public string vStateName { get; set; }
        public string vCode { get; set; }
        public bool bDRAvailable { get; set; }
        public decimal mDRPrice { get; set; }
    }

    // ---- Courses ----
    public class PortalCourseDto
    {
        public int courseId { get; set; }
        public string vCourseName { get; set; }
        public string nDescription { get; set; }
        public string nDescription2 { get; set; }
        public decimal mRetailFee { get; set; }
        public decimal mDiscountFee { get; set; }
        public bool bVideoCourse { get; set; }
    }

    // ---- Delivery ----
    public class PortalDeliveryDto
    {
        public int deliveryId { get; set; }
        public string vDelivery { get; set; }
        public string vDetail { get; set; }
        public decimal mPrice { get; set; }
        public bool bRushProc { get; set; }
        public bool bRushProcEdit { get; set; }
        public bool bIsActive { get; set; }
        public int iSpeed { get; set; }
        public int bIsDefault { get; set; }
        public string? vDelivery2 { get; set; }
    }

    // ---- Add-ons (MastOptions) ----
    public class PortalOptionDto
    {
        public int optionId { get; set; }        // MastOptions.ID
        public string vOption { get; set; }
        public string vDetail { get; set; }
        public decimal mPrice { get; set; }
        public int iBillItem { get; set; }
    }

    // ---- Order placement ----
    public class PortalOrderDto
    {
        public int stateId { get; set; }
        public int courseId { get; set; }

        // delivery / DR / add-ons
        public int iDelivery { get; set; }       // 0 = none
        public int iDrivingRecord { get; set; }  // 0 = none
        public bool bRushProcessing { get; set; }
        public bool bEmailConfirmation { get; set; }
        public bool bAudioRead { get; set; }
        public bool bVideoCourse { get; set; }

        // new-user info (order page only collects email + phone)
        public string nEmail { get; set; }
        public string vPhoneNum1 { get; set; }

        
        // payment
        public int iPmntMethod { get; set; }     // 1 = Credit Card, 2 = Check / Money Order
        public string vNameOnCard { get; set; }
        public string vCardName { get; set; }
        public string vCardNum { get; set; }
 

    }

    public class PortalOrderResponseDto
    {
        public int studentId { get; set; }
        public int studentCourseId { get; set; }
        public string setupToken { get; set; }   // short-lived, for the setup wizard
        public decimal orderTotal { get; set; }
    }

    public class PortalSetupProfileDto
    {
        public string nEmail { get; set; } = "";
        public string vFirstName { get; set; } = "";
        public string? vMiddleInitial { get; set; }
        public string vLastName { get; set; } = "";
        public string? vSuffix { get; set; }
        public DateTime? dtDOB { get; set; }
        public string? vEyeColour { get; set; }
        public string? cGender { get; set; }
        public string? vDrivingLicNum { get; set; }
        public int? iDrivingLicState { get; set; }
        public string? vPhoneNum1 { get; set; }
        public string? vPhoneNum2 { get; set; }
        public string? vShipAddr { get; set; }
        public string? vShipAppSuit { get; set; }
        public string? vShipCity { get; set; }
        public int? iShipState { get; set; }
        public string? vShipZip { get; set; }
    }

    public class PortalSetupCompleteDto
    {
        [Required]
        [StringLength(128, MinimumLength = 8)]
        public string nPassword { get; set; } = "";

        [Required]
        [Compare(nameof(nPassword))]
        public string confirmPassword { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string vFirstName { get; set; } = "";

        [StringLength(1)]
        public string? vMiddleInitial { get; set; }

        [Required]
        [StringLength(30)]
        public string vLastName { get; set; } = "";

        [StringLength(10)]
        public string? vSuffix { get; set; }

        [Required]
        public DateTime? dtDOB { get; set; }

        [StringLength(20)]
        public string? vEyeColour { get; set; }

        [Required]
        [RegularExpression("^(M|F)$")]
        public string cGender { get; set; } = "";

        [StringLength(30)]
        public string? vDrivingLicNum { get; set; }

        public int? iDrivingLicState { get; set; }

        [Required]
        [Phone]
        [StringLength(15)]
        public string vPhoneNum1 { get; set; } = "";

        [Phone]
        [StringLength(15)]
        public string? vPhoneNum2 { get; set; }

        [Required]
        [StringLength(30)]
        public string vShipAddr { get; set; } = "";

        [StringLength(20)]
        public string? vShipAppSuit { get; set; }

        [Required]
        [StringLength(30)]
        public string vShipCity { get; set; } = "";

        [Required]
        [Range(1, int.MaxValue)]
        public int? iShipState { get; set; }

        [Required]
        [RegularExpression("^\\d{5}$")]
        public string vShipZip { get; set; } = "";
    }
}
