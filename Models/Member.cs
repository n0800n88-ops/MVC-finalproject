using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace FinalProject.Models
{
    public class Member
    {
        [Required]
        [DisplayName("會員編號")]
        [Key]
        public int MemberId { get; set; }

        [Required]
        [RegularExpression("^[男女]$", ErrorMessage = "會員性別只能輸入男或女")]
        [DisplayName("會員性別")]
        public string MemberGender { get; set; }

        [Required]
        //[StringLength(50)]
        [DisplayName("會員姓名")]
        public string MemberName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayName("會員生日")]
        public DateTime MemberBirthday { get; set; }

        [Required]
        [RegularExpression(@"^09\d{2}\-?\d{3}\-?\d{3}$", ErrorMessage = "需為09xx-xxx-xxx")]
        [DisplayName("會員電話")]
        public string MemberPhone { get; set; }

    }
}
