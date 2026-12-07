using System.ComponentModel.DataAnnotations;
using HelpDeskMini.Web.Validation.RequestValidations;

namespace HelpDeskMini.Web.Models.Requests;

public class RequestsCreateViewModel
{
    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Полето {0} трябва да е между {2} и {1} символа.")]
    [Display(Name = "Заглавие")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [MaxLength(20, ErrorMessage = "Полето {0} не може да е повече от {1} символа.")]
    [Range(100, 599, ErrorMessage = "Полето {0} трябва да е номер между {1} и {2}.")]
    [Display(Name = "Кабинет")]
    public string Cabinet { get; set; } = string.Empty;

    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Полето {0} трябва да е между {2} и {1} символа.")]
    [MinimumWords(2)]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [RegularExpression("^(Нисък|Среден|Висок)$", ErrorMessage = "Изберете валиден приоритет.")]
    [Display(Name = "Приоритет")]
    public string Priority { get; set; } = string.Empty;

    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [RegularExpression("^(Нова|В процес|Решена)$", ErrorMessage = "Изберете валиден статус.")]
    [Display(Name = "Статус")]
    public string Status { get; set; } = "Нова";

    [Display(Name = "Отдел (допълнително)")]
    public int? DepartmentId { get; set; }

    [Display(Name = "Отговорен техник (допълнително)")]
    public int? TechnicianId { get; set; }
}
