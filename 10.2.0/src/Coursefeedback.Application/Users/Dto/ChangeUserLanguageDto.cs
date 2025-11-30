using System.ComponentModel.DataAnnotations;

namespace Coursefeedback.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}