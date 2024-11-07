using Gama_Model.ViewModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GamaWebApplication.Helpers
{
    public static class Utilities
    {
        public static float CalculateSum(List<dynamic> dynamicList, string columnName)
        {
            float sum = 0;

            foreach (IDictionary<string, object> keyValue in dynamicList)
            {
                if (keyValue.ContainsKey(columnName))
                {
                    try
                    {
                        sum += (float)keyValue[columnName];
                    }
                    catch (Exception ex)
                    {

                        sum += 0;
                    }
                }
            }

            return sum;
        }

        public static UserViewModel GetUserDetailsFromUserClaims(HttpContext context)
        {
            UserViewModel userProfileViewModel = new UserViewModel();
            var identity = context.User;

            if (identity != null && identity.Identity.IsAuthenticated)
            {
                // Get the claims values
                var username = identity.Claims.Where(c => c.Type == ClaimTypes.Name)
                                   .Select(c => c.Value).SingleOrDefault();
                var userId = identity.Claims.Where(c => c.Type == ClaimTypes.Sid)
                                   .Select(c => c.Value).SingleOrDefault();
                var role = identity.Claims.Where(c => c.Type == ClaimTypes.Role)
                                   .Select(c => c.Value).SingleOrDefault();
                var friendlyName = identity.Claims.Where(c => c.Type == ClaimTypes.GivenName)
                                   .Select(c => c.Value).SingleOrDefault();
                var foundryId = identity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier)
                   .Select(c => c.Value).SingleOrDefault();
                var customerId = identity.Claims.Where(c => c.Type == ClaimTypes.Country)
                   .Select(c => c.Value).SingleOrDefault();
                var foundryName = identity.Claims.Where(c => c.Type == ClaimTypes.HomePhone)
                   .Select(c => c.Value).SingleOrDefault();
                var customerName = identity.Claims.Where(c => c.Type == ClaimTypes.MobilePhone)
                   .Select(c => c.Value).SingleOrDefault();

                userProfileViewModel.UserId = Guid.Parse(userId);
                userProfileViewModel.UserName = username;
                userProfileViewModel.RoleName = role;
                userProfileViewModel.FriendlyName = friendlyName;
                userProfileViewModel.FoundryId = string.IsNullOrEmpty(customerId) ? 0 : Convert.ToInt32(foundryId);
                userProfileViewModel.CustomerId = string.IsNullOrEmpty(customerId) ? 0 : Convert.ToInt32(customerId);
                userProfileViewModel.FoundryName = foundryName;
                userProfileViewModel.CustomerName = customerName;
            }

            return userProfileViewModel;
        }
    }
}
