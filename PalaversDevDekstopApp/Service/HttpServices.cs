using System;
using System.Threading.Tasks;
using Palavers.Desktop.Ref;
using Palavers.Desktop.Ref.Request;
using RestSharp;

namespace Palavers.Desktop.Service;

public class HttpServices
{
  private static readonly RestClient Client = new RestClient();
  private static string _refreshToken = null;
  private static string _currentToken = null;

  public HttpServices()
  {
    Client.AddDefaultHeader("accept", "*/*");
    Client.AddDefaultHeader("content-type", "application/json");
  }

  public static async Task<RestResponse> SendPostRequest(string apiEndpoint, object body)
  {
    RestRequest request = new RestRequest(ApiEndpoint.BaseUrl + apiEndpoint, Method.Post);
    request.AddJsonBody(body);
    if (!string.IsNullOrEmpty(_currentToken))
      request.AddHeader("Authorization", "Bearer " + _currentToken);
    await LoggersServices.Log("HTTP Handler", $"Sending post request to {ApiEndpoint.BaseUrl}{apiEndpoint}", 0);
    try
    {
      RestResponse restResponse = await Client.ExecuteAsync(request);
      return restResponse;
    }
    catch (Exception ex)
    {
      await LoggersServices.Log("HTTP Handler", $"Error while sending to {ApiEndpoint.BaseUrl}{apiEndpoint}, {ex.Message}", 3);
      Console.WriteLine(ex);
      return null;
    }
  }

  public static async Task<RestResponse> SendGetRequest(string apiEndpoint)
  {
    RestRequest request = new RestRequest(ApiEndpoint.BaseUrl + apiEndpoint);
    if (!string.IsNullOrEmpty(_currentToken))
      request.AddHeader("Authorization", "Bearer " + _currentToken);
    await LoggersServices.Log("HTTP Handler", $"Sending get request to {ApiEndpoint.BaseUrl}{apiEndpoint}", 0);
    try
    {
      RestResponse result = await Client.ExecuteAsync(request);
      if (result.IsSuccessStatusCode)
        return result;
      await LoggersServices.Log("HTTP Handler", $"Sending get request to {ApiEndpoint.BaseUrl + apiEndpoint} throw an error {result.StatusCode}", 2);
      return result;
    }
    catch (Exception ex)
    {
      await LoggersServices.Log("HTTP Handler", $"Error while sending to {ApiEndpoint.BaseUrl}{apiEndpoint}, {ex.Message}", 3);
      Console.WriteLine(ex);
      return null;
    }
  }

  public static async Task<RestResponse> RenewToken()
  {
    await LoggersServices.Log("HTTP Handler", "Begin renew token", 0);
    RestRequest request = new RestRequest(ApiEndpoint.BaseUrl + ApiEndpoint.SignInToken, Method.Post);
    AccountControllerModels.GetNewTokenModel param = new AccountControllerModels.GetNewTokenModel
    {
      RefreshToken = _refreshToken
    };
    request.AddJsonBody(param);
    request.AddHeader("content-type", "application/json");
    request.AddHeader("accept", "*/*");
    await LoggersServices.Log("HTTP Handler", $"Sending post request to {ApiEndpoint.BaseUrl}{ApiEndpoint.SignInToken}", 0);
    try
    {
      RestResponse restResponse = await Client.ExecuteAsync(request);
      return restResponse;
    }
    catch (Exception ex)
    {
      await LoggersServices.Log("HTTP Handler", $"Error while sending to {ApiEndpoint.BaseUrl}{ApiEndpoint.SignInToken}, {ex.Message}", 3);
      Console.WriteLine(ex);
      return null;
    }
  }

  public static async void SetRefreshToken(string? refreshToken, string? token)
  {
    _refreshToken = refreshToken ?? _refreshToken;
    _currentToken = token ?? _refreshToken;
    await LoggersServices.Log("HTTP Handler", "Storing token and refresh token", 0);
  }
}
