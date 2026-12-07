using AutoMapper;
using HelpDeskMini.Services.DTOs.Requests;
using HelpDeskMini.Web.Models.Requests;

namespace HelpDeskMini.Web.Mappings;

public class WebProfile : Profile
{
    public WebProfile()
    {
        CreateMap<RequestsCreateDto, RequestsCreateViewModel>()
            .ReverseMap();
    }
}
