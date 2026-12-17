using System;
using System.Collections.Generic;
using System.Text.Json;
using Increase.Api.Core;
using SecurityAuditLogs = Increase.Api.Models.SecurityAuditLogs;

namespace Increase.Api.Tests.Models.SecurityAuditLogs;

public class SecurityAuditLogListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLogListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
                    Action = new()
                    {
                        AuthorizedOAuthApplication = new(),
                        Category = SecurityAuditLogs::Category.TransferredGroupOwnership,
                        ChangedPassword = new(),
                        ChangedRole = new("team_member_email"),
                        CreatedGroup = new(),
                        CreatedGroupInvitation = new("team_member_email"),
                        CreatedOAuthConnection = new(),
                        CreatedProductionApiKey = new(),
                        DeactivatedOAuthConnection = new(),
                        DeletedProductionApiKey = new(),
                        DisabledApiTransferApprovals = new("program_id"),
                        DisabledDashboardTransferApprovals = new("program_id"),
                        DisabledMultifactor = new(),
                        EnabledApiTransferApprovals = new("program_id"),
                        EnabledDashboardTransferApprovals = new("program_id"),
                        EnabledMultifactor = new(),
                        JoinedGroup = new(),
                        LeftGroup = new(),
                        RemovedUser = new("team_member_email"),
                        TransferredGroupOwnership = new("new_owner@example.com"),
                        UpdatedProductionApiKeyAllowedIPAddresses = new(),
                    },
                    Actor = new()
                    {
                        Category = SecurityAuditLogs::ActorCategory.User,
                        User = new("user@example.com"),
                    },
                    CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                    IPAddress = null,
                    Type = SecurityAuditLogs::Type.SecurityAuditLog,
                    UserAgent = null,
                },
            ],
            NextCursor = "v57w5d",
        };

        List<SecurityAuditLogs::SecurityAuditLog> expectedData =
        [
            new()
            {
                ID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
                Action = new()
                {
                    AuthorizedOAuthApplication = new(),
                    Category = SecurityAuditLogs::Category.TransferredGroupOwnership,
                    ChangedPassword = new(),
                    ChangedRole = new("team_member_email"),
                    CreatedGroup = new(),
                    CreatedGroupInvitation = new("team_member_email"),
                    CreatedOAuthConnection = new(),
                    CreatedProductionApiKey = new(),
                    DeactivatedOAuthConnection = new(),
                    DeletedProductionApiKey = new(),
                    DisabledApiTransferApprovals = new("program_id"),
                    DisabledDashboardTransferApprovals = new("program_id"),
                    DisabledMultifactor = new(),
                    EnabledApiTransferApprovals = new("program_id"),
                    EnabledDashboardTransferApprovals = new("program_id"),
                    EnabledMultifactor = new(),
                    JoinedGroup = new(),
                    LeftGroup = new(),
                    RemovedUser = new("team_member_email"),
                    TransferredGroupOwnership = new("new_owner@example.com"),
                    UpdatedProductionApiKeyAllowedIPAddresses = new(),
                },
                Actor = new()
                {
                    Category = SecurityAuditLogs::ActorCategory.User,
                    User = new("user@example.com"),
                },
                CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                IPAddress = null,
                Type = SecurityAuditLogs::Type.SecurityAuditLog,
                UserAgent = null,
            },
        ];
        string expectedNextCursor = "v57w5d";

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedNextCursor, model.NextCursor);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLogListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
                    Action = new()
                    {
                        AuthorizedOAuthApplication = new(),
                        Category = SecurityAuditLogs::Category.TransferredGroupOwnership,
                        ChangedPassword = new(),
                        ChangedRole = new("team_member_email"),
                        CreatedGroup = new(),
                        CreatedGroupInvitation = new("team_member_email"),
                        CreatedOAuthConnection = new(),
                        CreatedProductionApiKey = new(),
                        DeactivatedOAuthConnection = new(),
                        DeletedProductionApiKey = new(),
                        DisabledApiTransferApprovals = new("program_id"),
                        DisabledDashboardTransferApprovals = new("program_id"),
                        DisabledMultifactor = new(),
                        EnabledApiTransferApprovals = new("program_id"),
                        EnabledDashboardTransferApprovals = new("program_id"),
                        EnabledMultifactor = new(),
                        JoinedGroup = new(),
                        LeftGroup = new(),
                        RemovedUser = new("team_member_email"),
                        TransferredGroupOwnership = new("new_owner@example.com"),
                        UpdatedProductionApiKeyAllowedIPAddresses = new(),
                    },
                    Actor = new()
                    {
                        Category = SecurityAuditLogs::ActorCategory.User,
                        User = new("user@example.com"),
                    },
                    CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                    IPAddress = null,
                    Type = SecurityAuditLogs::Type.SecurityAuditLog,
                    UserAgent = null,
                },
            ],
            NextCursor = "v57w5d",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::SecurityAuditLogListPageResponse>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLogListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
                    Action = new()
                    {
                        AuthorizedOAuthApplication = new(),
                        Category = SecurityAuditLogs::Category.TransferredGroupOwnership,
                        ChangedPassword = new(),
                        ChangedRole = new("team_member_email"),
                        CreatedGroup = new(),
                        CreatedGroupInvitation = new("team_member_email"),
                        CreatedOAuthConnection = new(),
                        CreatedProductionApiKey = new(),
                        DeactivatedOAuthConnection = new(),
                        DeletedProductionApiKey = new(),
                        DisabledApiTransferApprovals = new("program_id"),
                        DisabledDashboardTransferApprovals = new("program_id"),
                        DisabledMultifactor = new(),
                        EnabledApiTransferApprovals = new("program_id"),
                        EnabledDashboardTransferApprovals = new("program_id"),
                        EnabledMultifactor = new(),
                        JoinedGroup = new(),
                        LeftGroup = new(),
                        RemovedUser = new("team_member_email"),
                        TransferredGroupOwnership = new("new_owner@example.com"),
                        UpdatedProductionApiKeyAllowedIPAddresses = new(),
                    },
                    Actor = new()
                    {
                        Category = SecurityAuditLogs::ActorCategory.User,
                        User = new("user@example.com"),
                    },
                    CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                    IPAddress = null,
                    Type = SecurityAuditLogs::Type.SecurityAuditLog,
                    UserAgent = null,
                },
            ],
            NextCursor = "v57w5d",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::SecurityAuditLogListPageResponse>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<SecurityAuditLogs::SecurityAuditLog> expectedData =
        [
            new()
            {
                ID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
                Action = new()
                {
                    AuthorizedOAuthApplication = new(),
                    Category = SecurityAuditLogs::Category.TransferredGroupOwnership,
                    ChangedPassword = new(),
                    ChangedRole = new("team_member_email"),
                    CreatedGroup = new(),
                    CreatedGroupInvitation = new("team_member_email"),
                    CreatedOAuthConnection = new(),
                    CreatedProductionApiKey = new(),
                    DeactivatedOAuthConnection = new(),
                    DeletedProductionApiKey = new(),
                    DisabledApiTransferApprovals = new("program_id"),
                    DisabledDashboardTransferApprovals = new("program_id"),
                    DisabledMultifactor = new(),
                    EnabledApiTransferApprovals = new("program_id"),
                    EnabledDashboardTransferApprovals = new("program_id"),
                    EnabledMultifactor = new(),
                    JoinedGroup = new(),
                    LeftGroup = new(),
                    RemovedUser = new("team_member_email"),
                    TransferredGroupOwnership = new("new_owner@example.com"),
                    UpdatedProductionApiKeyAllowedIPAddresses = new(),
                },
                Actor = new()
                {
                    Category = SecurityAuditLogs::ActorCategory.User,
                    User = new("user@example.com"),
                },
                CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                IPAddress = null,
                Type = SecurityAuditLogs::Type.SecurityAuditLog,
                UserAgent = null,
            },
        ];
        string expectedNextCursor = "v57w5d";

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedNextCursor, deserialized.NextCursor);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLogListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
                    Action = new()
                    {
                        AuthorizedOAuthApplication = new(),
                        Category = SecurityAuditLogs::Category.TransferredGroupOwnership,
                        ChangedPassword = new(),
                        ChangedRole = new("team_member_email"),
                        CreatedGroup = new(),
                        CreatedGroupInvitation = new("team_member_email"),
                        CreatedOAuthConnection = new(),
                        CreatedProductionApiKey = new(),
                        DeactivatedOAuthConnection = new(),
                        DeletedProductionApiKey = new(),
                        DisabledApiTransferApprovals = new("program_id"),
                        DisabledDashboardTransferApprovals = new("program_id"),
                        DisabledMultifactor = new(),
                        EnabledApiTransferApprovals = new("program_id"),
                        EnabledDashboardTransferApprovals = new("program_id"),
                        EnabledMultifactor = new(),
                        JoinedGroup = new(),
                        LeftGroup = new(),
                        RemovedUser = new("team_member_email"),
                        TransferredGroupOwnership = new("new_owner@example.com"),
                        UpdatedProductionApiKeyAllowedIPAddresses = new(),
                    },
                    Actor = new()
                    {
                        Category = SecurityAuditLogs::ActorCategory.User,
                        User = new("user@example.com"),
                    },
                    CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                    IPAddress = null,
                    Type = SecurityAuditLogs::Type.SecurityAuditLog,
                    UserAgent = null,
                },
            ],
            NextCursor = "v57w5d",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLogListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "security_audit_log_j8yr0rnv3ohe4mn1jaef",
                    Action = new()
                    {
                        AuthorizedOAuthApplication = new(),
                        Category = SecurityAuditLogs::Category.TransferredGroupOwnership,
                        ChangedPassword = new(),
                        ChangedRole = new("team_member_email"),
                        CreatedGroup = new(),
                        CreatedGroupInvitation = new("team_member_email"),
                        CreatedOAuthConnection = new(),
                        CreatedProductionApiKey = new(),
                        DeactivatedOAuthConnection = new(),
                        DeletedProductionApiKey = new(),
                        DisabledApiTransferApprovals = new("program_id"),
                        DisabledDashboardTransferApprovals = new("program_id"),
                        DisabledMultifactor = new(),
                        EnabledApiTransferApprovals = new("program_id"),
                        EnabledDashboardTransferApprovals = new("program_id"),
                        EnabledMultifactor = new(),
                        JoinedGroup = new(),
                        LeftGroup = new(),
                        RemovedUser = new("team_member_email"),
                        TransferredGroupOwnership = new("new_owner@example.com"),
                        UpdatedProductionApiKeyAllowedIPAddresses = new(),
                    },
                    Actor = new()
                    {
                        Category = SecurityAuditLogs::ActorCategory.User,
                        User = new("user@example.com"),
                    },
                    CreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z"),
                    IPAddress = null,
                    Type = SecurityAuditLogs::Type.SecurityAuditLog,
                    UserAgent = null,
                },
            ],
            NextCursor = "v57w5d",
        };

        SecurityAuditLogs::SecurityAuditLogListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
