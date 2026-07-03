using System.IdentityModel.Tokens.Jwt;

namespace Lampose_Rider.Utilities
{
    public static class JwtHelper
    {
        public static int GetUserId(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var value = jwt.Claims.FirstOrDefault(x => x.Type == "UserId")?.Value;

            return value != null ? int.Parse(value) : 0;
        }

        public static int GetRiderId(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var value = jwt.Claims.FirstOrDefault(x => x.Type == "Rider_Id")?.Value;

            return value != null ? int.Parse(value) : 0;
        }
        public static int GetRestaurantId(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var value = jwt.Claims.FirstOrDefault(x => x.Type == "RestaurantId")?.Value;

            return value != null ? int.Parse(value) : 0;
        }
    }
}
