using Hotelmanagement.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Hotelmanagement.Controllers
{
    /// <summary>
    /// This is the base controller for all other controllers in the application. It provides common functionality such as decoding JWT tokens to extract user information and retrieving claim values from the token.
    /// This allows derived controllers to easily access user information without having to duplicate code for token decoding and claim retrieval.
    /// </summary>
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        /// <summary>
        /// This method decodes the JWT token from the Authorization header of the incoming HTTP request and extracts user information such as UserId, Username, Email, Role, and Jti (JWT ID) from the token claims.
        /// It returns a JWTUserDto object containing this information. If the token is missing or invalid, it will throw an exception.
        /// </summary>
        /// <returns></returns>
        protected JWTUserDto DecodeJWT()
        {
            var userModel = new JWTUserDto();
            try
            {
                if (Request != null)
                {
                    var stream = Request.Headers.FirstOrDefault(x => x.Key == "Authorization").Value;
                    if (!string.IsNullOrEmpty(stream))
                    {
                        var token = stream.ToString().Split(" ").LastOrDefault();
                        var handler = new JwtSecurityTokenHandler();
                        JwtSecurityToken parsedToken = handler.ReadJwtToken(token);

                        // used this token on auth service
                        //var claims = new List<Claim>
                        //{
                        //    new Claim(ClaimTypes.NameIdentifier, user.GlobalUserId.ToString()),
                        //    new Claim(ClaimTypes.Name, user.GlobalUserName),
                        //    new Claim(ClaimTypes.Role, user.GlobalUserGroup),
                        //    new Claim(ClaimTypes.Sid, user.GlobalUnitId.ToString()),
                        //    new Claim("UnitName", user.GlobalUnitName ?? "")
                        //};
                        foreach (Claim claim in parsedToken.Claims)
                        {
                            switch (claim.Type)
                            {
                                case ClaimTypes.NameIdentifier:
                                    userModel.UserId = int.Parse(claim.Value);
                                    break;
                                case ClaimTypes.Name:
                                    userModel.Username = claim.Value;
                                    break;
                                case ClaimTypes.Email:
                                    userModel.Email = claim.Value;
                                    break;
                                case ClaimTypes.Role:
                                    userModel.Role = claim.Value;
                                    break;
                                case JwtRegisteredClaimNames.Jti:
                                    userModel.Jti = claim.Value;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return userModel;
        }
        /// <summary>
        /// This property retrieves the current user's ID from the JWT token claims.
        /// It uses the GetClaimValue method to extract the value of the NameIdentifier claim,
        /// which is expected to contain the user's ID. If the claim is missing or invalid, it throws an UnauthorizedAccessException.
        /// </summary>
        protected int CurrentUserId => GetClaimValue<int>(ClaimTypes.NameIdentifier);
        /// <summary>
        /// This property retrieves the current user's username from the JWT token claims.
        /// </summary>
        protected string UserRole => GetClaimValue<string>(ClaimTypes.Role);
        /// <summary>
        /// This property retrieves the current user's email from the JWT token claims.
        /// </summary>
        protected string UserEmail => GetClaimValue<string>(ClaimTypes.Email);

        /// <summary>
        /// This private method is a generic method that retrieves the value of a specified claim type from the JWT token claims.
        /// It checks if the claim exists and has a value, and if so, it converts the claim value to the specified type T using a TypeConverter.
        /// If the claim is missing or invalid, it throws an UnauthorizedAccessException.
        /// This method is used by the CurrentUserId, UserRole, and UserEmail properties to retrieve specific claim values from the token.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="claimType"></param>
        /// <returns></returns>
        /// <exception cref="UnauthorizedAccessException"></exception>
        private T GetClaimValue<T>(string claimType)
        {
            // Check if the User or Identity exists
            Claim? claim = User?.FindFirst(claimType);

            if (claim == null || string.IsNullOrEmpty(claim.Value))
            {
                throw new UnauthorizedAccessException("Required claim is missing or the token is invalid.");
            }
            // Convert the claim value to the specified type T
            var converter = TypeDescriptor.GetConverter(typeof(T));
            return (T)converter.ConvertFromInvariantString(claim.Value)!;
        }

        /// <summary>
        /// this function used to get running method name
        /// </summary>
        protected string FunctionName
        {
            get
            {
                try
                {
                    var st = new System.Diagnostics.StackTrace();
                    var sf = st.GetFrame(1);

                    // Check for null BEFORE accessing sf.GetMethod()
                    if (sf != null)
                    {
                        var currentMethodName = sf.GetMethod();
                        if (currentMethodName != null) // Also check if currentMethodName is null (unlikely but possible)
                        {
                            if (currentMethodName.Name == "MoveNext")
                                return currentMethodName.ReflectedType?.FullName ?? string.Empty; // Null-conditional operator and null-coalescing
                            else
                                return currentMethodName.Name;
                        }
                    }

                    return string.Empty; // Return empty if sf or currentMethodName is null

                }
                catch (Exception)
                {
                    return string.Empty; // Return empty on error
                }
            }
        }

    }
}
