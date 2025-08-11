using System.ComponentModel;

namespace FlyDubaiSearchApp.Application.Common.Enum
{
    public enum ResponseMessageEnum
    {
        [Description("Request completed successfully.")]
        Success,

        [Description("The requested resource was not found.")]
        NotFound,

        [Description("One or more validation errors occurred.")]
        ValidationError,

        [Description("Authentication Failed")]
        Unauthorized,

        [Description("You do not have permission to access this resource.")]
        Forbidden,

        [Description("An unexpected error occurred on the server.")]
        ServerError,

        [Description("Invalid Credentials.")]
        InvalidCredential,

        [Description("User Claim Missing")]
        UserClaimisMissing,

        [Description("Reservation Done Successfully")]
        ReservationDone,

        [Description("Filter value contains invalid data")]
        FilterValueValidation,

        [Description("Check out date should be greater than or Equal to Check in Date")]
        DateInputValidation

    }
}
