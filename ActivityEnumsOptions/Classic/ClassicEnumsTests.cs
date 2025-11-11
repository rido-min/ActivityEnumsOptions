using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ActivityEnumsOptions.Classic;


public enum ChannelIds
{
    [EnumMember(Value = "msteams")]
    MsTeams,
    [EnumMember(Value = "webchat")]
    WebChat,
    [EnumMember(Value = "bizchat")]
    BizChat
}

public enum ActivityTypes
{
    [EnumMember(Value = "message")]
    Message,
    [EnumMember(Value = "conversationUpdate")]
    ConversationUpdate,
    [EnumMember(Value = "event")]
    Event,
    [EnumMember(Value = "invoke")]
    Invoke,
    [EnumMember(Value = "invokeResponse")]
    InvokeResponse,
    [EnumMember(Value = "typing")]
    Typing,
    [EnumMember(Value = "deleteUserData")]
    DeleteUserData,
    [EnumMember(Value = "contactRelationUpdate")]
    ContactRelationUpdate,
    [EnumMember(Value = "installationUpdate")]
    InstallationUpdate,
    [EnumMember(Value = "messageReaction")]
    MessageReaction
}

public class AnActivityDefinition
{
    private static readonly JsonSerializerOptions s_jsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ChannelIds? ChannelId { get; set; }
    public string? Id { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActivityTypes? Type { get; set; }
    public string? Text { get; set; }

    public static AnActivityDefinition CreateMessageActivity(string text) => new()
    {
        Type = ActivityTypes.Message,
        ChannelId = ChannelIds.MsTeams,
        Id = Guid.NewGuid().ToString(),
        Text = text
    };

    public string ToJsonString() =>
        JsonSerializer.Serialize(this, s_jsonSerializerOptions);
    public static AnActivityDefinition? FromJsonString(string json) =>
        JsonSerializer.Deserialize<AnActivityDefinition>(json, s_jsonSerializerOptions);
}

public class ClassicEnumsTests
{
    [Fact]
    public void TestActivityDefinitionCreation()
    {
        AnActivityDefinition activity = AnActivityDefinition.CreateMessageActivity("Hello, World!");
        Assert.Equal(ActivityTypes.Message, activity.Type);
        Assert.Equal(ChannelIds.MsTeams, activity.ChannelId);
        Assert.Equal("Hello, World!", activity.Text);
        Assert.False(string.IsNullOrEmpty(activity.Id));

        Assert.True(activity.Type == ActivityTypes.Message);
        Assert.True(activity.ChannelId == ChannelIds.MsTeams);
    }

    [Fact]
    public void TestActivityDefinitionUpdate()
    {
        AnActivityDefinition activity = AnActivityDefinition.CreateMessageActivity("Initial Text");
        activity.Text = "Updated Text";
        Assert.Equal("Updated Text", activity.Text);
    }

    [Fact]
    public void TestSerialization()
    {
        AnActivityDefinition activity = AnActivityDefinition.CreateMessageActivity("Serialize Me");
        string json = activity.ToJsonString();
        AnActivityDefinition? deserializedActivity = AnActivityDefinition.FromJsonString(json);
        Assert.NotNull(deserializedActivity);
        Assert.Equal(activity.Type, deserializedActivity.Type);
        Assert.Equal(activity.ChannelId, deserializedActivity.ChannelId);
        Assert.Equal(activity.Text, deserializedActivity.Text);
        Assert.Equal(activity.Id, deserializedActivity.Id);
    }

    [Fact]
    public void TestDeserialization()
    {
        string json = """
            {
                "channelId":"msteams",
                "id":"12345",
                "type":"message",
                "text":"Hello!"
            }
            """;
        AnActivityDefinition? activity = AnActivityDefinition.FromJsonString(json);
        Assert.NotNull(activity);
        Assert.Equal(ChannelIds.MsTeams, activity.ChannelId);
        Assert.Equal("12345", activity.Id);
        Assert.Equal(ActivityTypes.Message, activity.Type);
        Assert.Equal("Hello!", activity.Text);
    }
}
