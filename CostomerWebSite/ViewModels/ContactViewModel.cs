using System.ComponentModel.DataAnnotations;

namespace CostomerWebSite.ViewModels
{
	public class ContactViewModel:IValidatableObject
	{
		//定義顯示名稱
		[Display(Name="姓名")]
		//------------------
		//後端驗證(送給Controller ModelState.IsValid判斷)
		[Required(ErrorMessage ="姓名不可空白")]
		[StringLength(maximumLength:8,MinimumLength=2,ErrorMessage ="姓名至少2個字")]
		//------------------
		public string Name { get; set; }
		[Display(Name = "電子郵件")]
		[EmailAddress(ErrorMessage ="電子郵件格式錯誤")]
		//core 參考型別可加入?允許空值
		public string? Email { get; set; }
		[Display(Name = "連絡電話")]
		public string? Phone { get; set; }

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			if(string.IsNullOrEmpty(Email) && string.IsNullOrEmpty(Phone))
			{//yield return意思是回傳一個元素後,暫停,等下一次呼叫時,從暫停處繼續執行
				yield return new ValidationResult("電子郵件與聯絡電話請擇一填寫",new string[] { "Email","Phone"});
			}
		}
	}
}