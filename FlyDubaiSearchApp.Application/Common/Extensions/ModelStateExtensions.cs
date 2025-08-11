using FlyDubaiSearchApp.Application.Common.Responses;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FlyDubaiSearchApp.Application.Common.Extensions
{
    public static class ModelStateExtension
    {
        public static List<ValidationError> AllErrors(this ModelStateDictionary modelState)
        {
            return modelState.Keys.SelectMany(key => modelState[key].Errors.Select(x => new ValidationError(key, x.ErrorMessage))).ToList();
        }
    }
}
