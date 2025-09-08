using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.Connections.Client;
using Microsoft.AspNetCore.SignalR.Client;
using Palavers.Desktop.Ref;
using Palavers.Desktop.Ref.DataBaseModels.RedisModels;

namespace Palavers.Desktop.Service;

public class RealTimeServices
{
  private static HubConnection _hubConnection;

  public async Task Connection(string token)
  {
    _hubConnection = new HubConnectionBuilder().WithUrl(ApiEndpoint.BaseUrl + "me", (Action<HttpConnectionOptions>) (option => option.AccessTokenProvider = (Func<Task<string>>) (() => Task.FromResult<string>(token)))).Build();
    _hubConnection.On<string>("ConnectionLog", (Func<string, Task>) (message => OnConnectionLog(message)));
    _hubConnection.On<UserStatus, string>("ReceiveUpdateOnAFriendStatus", (Func<UserStatus, string, Task>) ((userStatus, userId) => UpdateFriendStatus(userStatus, userId)));
    _hubConnection.On<string, string>("ReceiveNotificationMessage", (Func<string, string, Task>) ((user, channelId) => UpdatePrivateChannel(user, channelId)));
    _hubConnection.On<string>("KickFromServer", (Func<string, Task>) (serverId => RemoveServerFromList(serverId)));
    _hubConnection.On<string>("BanFromServer", (Func<string, Task>) (serverId => RemoveServerFromList(serverId)));
    _hubConnection.On<string>("ServerDeleted", (Func<string, Task>) (serverId => RemoveServerFromList(serverId)));
    _hubConnection.On<string>("ServerUpdate", (Func<string, Task>) (serverId => UpdateServer(serverId)));
    await LoggersServices.Log("SignalR", "Connection Starting...", 0);
    await _hubConnection.StartAsync();
    await LoggersServices.Log("SignalR", "Connection Started !", 0);
  }

  private async Task<Task> UpdatePrivateChannel(string user, string channelId)
  {
    await LoggersServices.Log("SignalR Inbound", $"New message from {user} in {channelId} ", 0);
    //PrivateChannelModels.NewMessage(channelId);
    return Task.CompletedTask;
  }

  public static async Task TypingToChannel(string channelId)
  {
    await _hubConnection.InvokeAsync("ChannelUpdate", "Typing", channelId);
    await LoggersServices.Log("SignalR Outbound", $"Sent a channel update to channel {channelId} ", 0);
  }

  public static async Task StopTypingToChannel(string channelId)
  {
    await _hubConnection.InvokeAsync("ChannelUpdate", "CancelTyping", channelId);
    await LoggersServices.Log("SignalR Outbound", $"Sent a channel update to channel {channelId} ", 0);
  }

  public static async Task ChangeFocusedChannel(string channelId)
  {
    await _hubConnection.InvokeAsync("ChannelUpdate", "ChangeChannel", channelId);
    await LoggersServices.Log("SignalR Outbound", $"Sent a channel update to channel {channelId} ", 0);
  }

  public static async Task SentPrivateMessage(string recipientId, string channelId)
  {
    await _hubConnection.InvokeAsync("SentAMessage", recipientId, channelId);
    await LoggersServices.Log("SignalR Outbound", $"Sent a notification to every user in {channelId} ", 0);
  }

  public static async Task SubscribeToServer(string serverId)
  {
    await LoggersServices.Log("SignalR Outbound", $"Subscribing to the event of server {serverId} ", 0);
    await _hubConnection.InvokeAsync(nameof (SubscribeToServer), serverId);
  }

  private static async Task<Task> OnConnectionLog(string message)
  {
    await LoggersServices.Log("SignalR Inbound", message + " ", 0);
    return Task.CompletedTask;
  }

  private async Task<Task> UpdateFriendStatus(UserStatus userStatus, string userId)
  {
    //FriendsModels.UpdateFriendsStatus(userId, userStatus);
    await LoggersServices.Log("SignalR Inbound", $"Receive a friend status update, the friend {userId} is now {userStatus.OnlineUserStatus} ", 0);
    return Task.CompletedTask;
  }

  private async Task RemoveServerFromList(string serverId)
  {
    //MainApp.RemoveServer(serverId);
    await _hubConnection.InvokeAsync("ServerFocusing", serverId, "Leave");
    await LoggersServices.Log("SignalR Inbound", $"The server you where in {serverId} has been removed from your server list (Can be cause by a server Delete or you being kick/ban)", 0);
  }

  private async Task UpdateServer(string serverId)
  {
    await LoggersServices.Log("SignalR Inbound", $"The server {serverId} has updated their settings", 0);
  }
}
