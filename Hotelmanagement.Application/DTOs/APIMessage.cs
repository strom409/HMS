namespace Hotelmanagement.Common
{
    public static class APIMessage
    {
        public const string AccountNotActive = " Account is not active. Please contact your system administrator!";
        public const string SubscriptionExpire = " Subscription Expired! Please Contact to administrator!";
        public const string RegisterSuccess = " User registered successfully";
        public const string loginSuccess = " Login Successfully!";
        public const string loginFailed = " Invalid Creadentials";
        public const string AccountNotExist = " Account does not exist!";
        public const string InvalidUserNamePassword = " Invalid Username or Password!";
        public const string AccountExist = " User already exist!";
        public const string EmailExist = " Email Address Already Exist!";
        public const string EmailNotVerified = "Email address is not verified";

        public const string PasswordExpired = "Password has expired. Please change your password.";
        public const string PasswordUpdated = " Password updated successfully!";
        public const string PasswordFailed = " Password Changed Failed";
        public const string OldPasswordMismatch = " Old password does not match!";
        public const string PasswordResetEmailSent = " Email with instructions to reset password has been sent to your email!";
        public const string UserInactive = " User is inactive. Please contact your system administrator!";
        public const string ResetTokenNotValid = "Invalid or expired reset token.";
        public const string NewPasswordWarning = "New password must be different from the last 3 passwords.";

        public const string RecordDeleteSuccess = " Record deleted successfully!";
        public const string RecordDeleteFailed = " Record deletion failed!";
        public const string RecordFetched = " Record Fetched Successfully!";
        public const string RecordNotFound = " Record Not Found!";
        public const string RecordInsert = " Record Saved Successfully!";
        public const string RecordUpdated = " Record Updated Successfully!";
        public const string NoData = " No Data Found!";
        public const string Failed = " Record Saved/Update Failed!";
        public const string InvalidID = " Invalid ID. Please enter a valid ID that is not null or zero.";
        public const string InvalidIdError = " Invalid {0} ID. Please enter a valid ID that is not null or zero.";

        public const string TwoFaEnable = " Two factor authentication enabled successfully!";
        public const string TwoFaDisable = " Two factor authentication disabled successfully!";
        public const string TwoFaFail = " Two factor authentication failed!";
        public const string TwoFaAuthSuccess = " Two factor authentication Successfully!";
        public const string TwoFaAuthFail = " Two factor authentication failed!";

        public const string EmailFailed = " Email sending Failed!";
        public const string EmailSuccess = " Email sent successfuly!";
        public const string EmailNotExist = " Email address are not valid!";
        public const string InternalError = "Internal server error!";

    }
}
