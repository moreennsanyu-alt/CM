using System.Threading.Tasks;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using ServiceStack;

namespace ClinicManager.Win.Services;

public enum LoginResult
{
    Success, 
    InvalidCredentials,
    AccountLocked, 
    NotActivated,
    NoNetwork, 
    Timeout, 
    ServerError, 
    Unknown
}

public interface IAuthService
{
    Task<LoginResult> LoginAsync(string userName, string password);
}

public class AuthService : IAuthService
{
        private readonly JsonApiClient _client;

        public AuthService(JsonApiClient client) => _client = client;

        public async Task<LoginResult> LoginAsync(string userName, string password)
        {
            try
            {
                var response = await _client.SendAsync(new Authenticate
                {
                    provider = "credentials",
                    UserName = userName,
                    Password = password,
                    RememberMe = true
                });

                if (!string.IsNullOrEmpty(response.BearerToken))
                {
                    _client.BearerToken = response.BearerToken;
                    _client.RefreshToken = response.RefreshToken;
                }
                return LoginResult.Success;
            }
            catch (WebServiceException ex) { return Map(ex); }
            catch (HttpRequestException) { return LoginResult.NoNetwork; }
            catch (WebException) { return LoginResult.NoNetwork; }
            catch (TaskCanceledException) { return LoginResult.Timeout; }
        }

        private static LoginResult Map(WebServiceException ex)
        {
            // Adjust these two checks to match your server
            if (ex.ErrorMessage?.IndexOf("locked", StringComparison.OrdinalIgnoreCase) >= 0)
                return LoginResult.AccountLocked;
            if (ex.ErrorCode == "AccountNotActivated")
                return LoginResult.NotActivated;

            if (ex.StatusCode == 401) return LoginResult.InvalidCredentials;
            return ex.StatusCode >= 500 ? LoginResult.ServerError : LoginResult.Unknown;
        }
}
