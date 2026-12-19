using System;
using System.Text.Json;
using Increase.Api.Core;
using Increase.Api.Exceptions;
using SecurityAuditLogs = Increase.Api.Models.SecurityAuditLogs;

namespace Increase.Api.Tests.Models.SecurityAuditLogs;

public class SecurityAuditLogTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLog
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
        };

        string expectedID = "security_audit_log_j8yr0rnv3ohe4mn1jaef";
        SecurityAuditLogs::Action expectedAction = new()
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
        };
        SecurityAuditLogs::Actor expectedActor = new()
        {
            Category = SecurityAuditLogs::ActorCategory.User,
            User = new("user@example.com"),
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z");
        ApiEnum<string, SecurityAuditLogs::Type> expectedType =
            SecurityAuditLogs::Type.SecurityAuditLog;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAction, model.Action);
        Assert.Equal(expectedActor, model.Actor);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Null(model.IPAddress);
        Assert.Equal(expectedType, model.Type);
        Assert.Null(model.UserAgent);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLog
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::SecurityAuditLog>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLog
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::SecurityAuditLog>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "security_audit_log_j8yr0rnv3ohe4mn1jaef";
        SecurityAuditLogs::Action expectedAction = new()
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
        };
        SecurityAuditLogs::Actor expectedActor = new()
        {
            Category = SecurityAuditLogs::ActorCategory.User,
            User = new("user@example.com"),
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2020-01-31T23:59:59Z");
        ApiEnum<string, SecurityAuditLogs::Type> expectedType =
            SecurityAuditLogs::Type.SecurityAuditLog;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAction, deserialized.Action);
        Assert.Equal(expectedActor, deserialized.Actor);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Null(deserialized.IPAddress);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Null(deserialized.UserAgent);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLog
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
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::SecurityAuditLog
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
        };

        SecurityAuditLogs::SecurityAuditLog copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ActionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::Action
        {
            AuthorizedOAuthApplication = new(),
            Category = SecurityAuditLogs::Category.ChangedPassword,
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
            TransferredGroupOwnership = new("team_member_email"),
            UpdatedProductionApiKeyAllowedIPAddresses = new(),
        };

        SecurityAuditLogs::AuthorizedOAuthApplication expectedAuthorizedOAuthApplication = new();
        ApiEnum<string, SecurityAuditLogs::Category> expectedCategory =
            SecurityAuditLogs::Category.ChangedPassword;
        SecurityAuditLogs::ChangedPassword expectedChangedPassword = new();
        SecurityAuditLogs::ChangedRole expectedChangedRole = new("team_member_email");
        SecurityAuditLogs::CreatedGroup expectedCreatedGroup = new();
        SecurityAuditLogs::CreatedGroupInvitation expectedCreatedGroupInvitation = new(
            "team_member_email"
        );
        SecurityAuditLogs::CreatedOAuthConnection expectedCreatedOAuthConnection = new();
        SecurityAuditLogs::CreatedProductionApiKey expectedCreatedProductionApiKey = new();
        SecurityAuditLogs::DeactivatedOAuthConnection expectedDeactivatedOAuthConnection = new();
        SecurityAuditLogs::DeletedProductionApiKey expectedDeletedProductionApiKey = new();
        SecurityAuditLogs::DisabledApiTransferApprovals expectedDisabledApiTransferApprovals = new(
            "program_id"
        );
        SecurityAuditLogs::DisabledDashboardTransferApprovals expectedDisabledDashboardTransferApprovals =
            new("program_id");
        SecurityAuditLogs::DisabledMultifactor expectedDisabledMultifactor = new();
        SecurityAuditLogs::EnabledApiTransferApprovals expectedEnabledApiTransferApprovals = new(
            "program_id"
        );
        SecurityAuditLogs::EnabledDashboardTransferApprovals expectedEnabledDashboardTransferApprovals =
            new("program_id");
        SecurityAuditLogs::EnabledMultifactor expectedEnabledMultifactor = new();
        SecurityAuditLogs::JoinedGroup expectedJoinedGroup = new();
        SecurityAuditLogs::LeftGroup expectedLeftGroup = new();
        SecurityAuditLogs::RemovedUser expectedRemovedUser = new("team_member_email");
        SecurityAuditLogs::TransferredGroupOwnership expectedTransferredGroupOwnership = new(
            "team_member_email"
        );
        SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses expectedUpdatedProductionApiKeyAllowedIPAddresses =
            new();

        Assert.Equal(expectedAuthorizedOAuthApplication, model.AuthorizedOAuthApplication);
        Assert.Equal(expectedCategory, model.Category);
        Assert.Equal(expectedChangedPassword, model.ChangedPassword);
        Assert.Equal(expectedChangedRole, model.ChangedRole);
        Assert.Equal(expectedCreatedGroup, model.CreatedGroup);
        Assert.Equal(expectedCreatedGroupInvitation, model.CreatedGroupInvitation);
        Assert.Equal(expectedCreatedOAuthConnection, model.CreatedOAuthConnection);
        Assert.Equal(expectedCreatedProductionApiKey, model.CreatedProductionApiKey);
        Assert.Equal(expectedDeactivatedOAuthConnection, model.DeactivatedOAuthConnection);
        Assert.Equal(expectedDeletedProductionApiKey, model.DeletedProductionApiKey);
        Assert.Equal(expectedDisabledApiTransferApprovals, model.DisabledApiTransferApprovals);
        Assert.Equal(
            expectedDisabledDashboardTransferApprovals,
            model.DisabledDashboardTransferApprovals
        );
        Assert.Equal(expectedDisabledMultifactor, model.DisabledMultifactor);
        Assert.Equal(expectedEnabledApiTransferApprovals, model.EnabledApiTransferApprovals);
        Assert.Equal(
            expectedEnabledDashboardTransferApprovals,
            model.EnabledDashboardTransferApprovals
        );
        Assert.Equal(expectedEnabledMultifactor, model.EnabledMultifactor);
        Assert.Equal(expectedJoinedGroup, model.JoinedGroup);
        Assert.Equal(expectedLeftGroup, model.LeftGroup);
        Assert.Equal(expectedRemovedUser, model.RemovedUser);
        Assert.Equal(expectedTransferredGroupOwnership, model.TransferredGroupOwnership);
        Assert.Equal(
            expectedUpdatedProductionApiKeyAllowedIPAddresses,
            model.UpdatedProductionApiKeyAllowedIPAddresses
        );
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::Action
        {
            AuthorizedOAuthApplication = new(),
            Category = SecurityAuditLogs::Category.ChangedPassword,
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
            TransferredGroupOwnership = new("team_member_email"),
            UpdatedProductionApiKeyAllowedIPAddresses = new(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::Action>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::Action
        {
            AuthorizedOAuthApplication = new(),
            Category = SecurityAuditLogs::Category.ChangedPassword,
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
            TransferredGroupOwnership = new("team_member_email"),
            UpdatedProductionApiKeyAllowedIPAddresses = new(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::Action>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        SecurityAuditLogs::AuthorizedOAuthApplication expectedAuthorizedOAuthApplication = new();
        ApiEnum<string, SecurityAuditLogs::Category> expectedCategory =
            SecurityAuditLogs::Category.ChangedPassword;
        SecurityAuditLogs::ChangedPassword expectedChangedPassword = new();
        SecurityAuditLogs::ChangedRole expectedChangedRole = new("team_member_email");
        SecurityAuditLogs::CreatedGroup expectedCreatedGroup = new();
        SecurityAuditLogs::CreatedGroupInvitation expectedCreatedGroupInvitation = new(
            "team_member_email"
        );
        SecurityAuditLogs::CreatedOAuthConnection expectedCreatedOAuthConnection = new();
        SecurityAuditLogs::CreatedProductionApiKey expectedCreatedProductionApiKey = new();
        SecurityAuditLogs::DeactivatedOAuthConnection expectedDeactivatedOAuthConnection = new();
        SecurityAuditLogs::DeletedProductionApiKey expectedDeletedProductionApiKey = new();
        SecurityAuditLogs::DisabledApiTransferApprovals expectedDisabledApiTransferApprovals = new(
            "program_id"
        );
        SecurityAuditLogs::DisabledDashboardTransferApprovals expectedDisabledDashboardTransferApprovals =
            new("program_id");
        SecurityAuditLogs::DisabledMultifactor expectedDisabledMultifactor = new();
        SecurityAuditLogs::EnabledApiTransferApprovals expectedEnabledApiTransferApprovals = new(
            "program_id"
        );
        SecurityAuditLogs::EnabledDashboardTransferApprovals expectedEnabledDashboardTransferApprovals =
            new("program_id");
        SecurityAuditLogs::EnabledMultifactor expectedEnabledMultifactor = new();
        SecurityAuditLogs::JoinedGroup expectedJoinedGroup = new();
        SecurityAuditLogs::LeftGroup expectedLeftGroup = new();
        SecurityAuditLogs::RemovedUser expectedRemovedUser = new("team_member_email");
        SecurityAuditLogs::TransferredGroupOwnership expectedTransferredGroupOwnership = new(
            "team_member_email"
        );
        SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses expectedUpdatedProductionApiKeyAllowedIPAddresses =
            new();

        Assert.Equal(expectedAuthorizedOAuthApplication, deserialized.AuthorizedOAuthApplication);
        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.Equal(expectedChangedPassword, deserialized.ChangedPassword);
        Assert.Equal(expectedChangedRole, deserialized.ChangedRole);
        Assert.Equal(expectedCreatedGroup, deserialized.CreatedGroup);
        Assert.Equal(expectedCreatedGroupInvitation, deserialized.CreatedGroupInvitation);
        Assert.Equal(expectedCreatedOAuthConnection, deserialized.CreatedOAuthConnection);
        Assert.Equal(expectedCreatedProductionApiKey, deserialized.CreatedProductionApiKey);
        Assert.Equal(expectedDeactivatedOAuthConnection, deserialized.DeactivatedOAuthConnection);
        Assert.Equal(expectedDeletedProductionApiKey, deserialized.DeletedProductionApiKey);
        Assert.Equal(
            expectedDisabledApiTransferApprovals,
            deserialized.DisabledApiTransferApprovals
        );
        Assert.Equal(
            expectedDisabledDashboardTransferApprovals,
            deserialized.DisabledDashboardTransferApprovals
        );
        Assert.Equal(expectedDisabledMultifactor, deserialized.DisabledMultifactor);
        Assert.Equal(expectedEnabledApiTransferApprovals, deserialized.EnabledApiTransferApprovals);
        Assert.Equal(
            expectedEnabledDashboardTransferApprovals,
            deserialized.EnabledDashboardTransferApprovals
        );
        Assert.Equal(expectedEnabledMultifactor, deserialized.EnabledMultifactor);
        Assert.Equal(expectedJoinedGroup, deserialized.JoinedGroup);
        Assert.Equal(expectedLeftGroup, deserialized.LeftGroup);
        Assert.Equal(expectedRemovedUser, deserialized.RemovedUser);
        Assert.Equal(expectedTransferredGroupOwnership, deserialized.TransferredGroupOwnership);
        Assert.Equal(
            expectedUpdatedProductionApiKeyAllowedIPAddresses,
            deserialized.UpdatedProductionApiKeyAllowedIPAddresses
        );
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::Action
        {
            AuthorizedOAuthApplication = new(),
            Category = SecurityAuditLogs::Category.ChangedPassword,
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
            TransferredGroupOwnership = new("team_member_email"),
            UpdatedProductionApiKeyAllowedIPAddresses = new(),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::Action
        {
            AuthorizedOAuthApplication = new(),
            Category = SecurityAuditLogs::Category.ChangedPassword,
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
            TransferredGroupOwnership = new("team_member_email"),
            UpdatedProductionApiKeyAllowedIPAddresses = new(),
        };

        SecurityAuditLogs::Action copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AuthorizedOAuthApplicationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::AuthorizedOAuthApplication { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::AuthorizedOAuthApplication { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::AuthorizedOAuthApplication>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::AuthorizedOAuthApplication { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::AuthorizedOAuthApplication>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::AuthorizedOAuthApplication { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::AuthorizedOAuthApplication { };

        SecurityAuditLogs::AuthorizedOAuthApplication copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CategoryTest : TestBase
{
    [Theory]
    [InlineData(SecurityAuditLogs::Category.ChangedPassword)]
    [InlineData(SecurityAuditLogs::Category.CreatedGroup)]
    [InlineData(SecurityAuditLogs::Category.LeftGroup)]
    [InlineData(SecurityAuditLogs::Category.JoinedGroup)]
    [InlineData(SecurityAuditLogs::Category.EnabledMultifactor)]
    [InlineData(SecurityAuditLogs::Category.DisabledMultifactor)]
    [InlineData(SecurityAuditLogs::Category.CreatedGroupInvitation)]
    [InlineData(SecurityAuditLogs::Category.CreatedProductionApiKey)]
    [InlineData(SecurityAuditLogs::Category.DeletedProductionApiKey)]
    [InlineData(SecurityAuditLogs::Category.UpdatedProductionApiKeyAllowedIPAddresses)]
    [InlineData(SecurityAuditLogs::Category.TransferredGroupOwnership)]
    [InlineData(SecurityAuditLogs::Category.EnabledApiTransferApprovals)]
    [InlineData(SecurityAuditLogs::Category.DisabledApiTransferApprovals)]
    [InlineData(SecurityAuditLogs::Category.EnabledDashboardTransferApprovals)]
    [InlineData(SecurityAuditLogs::Category.DisabledDashboardTransferApprovals)]
    [InlineData(SecurityAuditLogs::Category.ChangedRole)]
    [InlineData(SecurityAuditLogs::Category.RemovedUser)]
    [InlineData(SecurityAuditLogs::Category.CreatedOAuthConnection)]
    [InlineData(SecurityAuditLogs::Category.DeactivatedOAuthConnection)]
    [InlineData(SecurityAuditLogs::Category.AuthorizedOAuthApplication)]
    public void Validation_Works(SecurityAuditLogs::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SecurityAuditLogs::Category> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SecurityAuditLogs::Category.ChangedPassword)]
    [InlineData(SecurityAuditLogs::Category.CreatedGroup)]
    [InlineData(SecurityAuditLogs::Category.LeftGroup)]
    [InlineData(SecurityAuditLogs::Category.JoinedGroup)]
    [InlineData(SecurityAuditLogs::Category.EnabledMultifactor)]
    [InlineData(SecurityAuditLogs::Category.DisabledMultifactor)]
    [InlineData(SecurityAuditLogs::Category.CreatedGroupInvitation)]
    [InlineData(SecurityAuditLogs::Category.CreatedProductionApiKey)]
    [InlineData(SecurityAuditLogs::Category.DeletedProductionApiKey)]
    [InlineData(SecurityAuditLogs::Category.UpdatedProductionApiKeyAllowedIPAddresses)]
    [InlineData(SecurityAuditLogs::Category.TransferredGroupOwnership)]
    [InlineData(SecurityAuditLogs::Category.EnabledApiTransferApprovals)]
    [InlineData(SecurityAuditLogs::Category.DisabledApiTransferApprovals)]
    [InlineData(SecurityAuditLogs::Category.EnabledDashboardTransferApprovals)]
    [InlineData(SecurityAuditLogs::Category.DisabledDashboardTransferApprovals)]
    [InlineData(SecurityAuditLogs::Category.ChangedRole)]
    [InlineData(SecurityAuditLogs::Category.RemovedUser)]
    [InlineData(SecurityAuditLogs::Category.CreatedOAuthConnection)]
    [InlineData(SecurityAuditLogs::Category.DeactivatedOAuthConnection)]
    [InlineData(SecurityAuditLogs::Category.AuthorizedOAuthApplication)]
    public void SerializationRoundtrip_Works(SecurityAuditLogs::Category rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SecurityAuditLogs::Category> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::Category>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::Category>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ChangedPasswordTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::ChangedPassword { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::ChangedPassword { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::ChangedPassword>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::ChangedPassword { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::ChangedPassword>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::ChangedPassword { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::ChangedPassword { };

        SecurityAuditLogs::ChangedPassword copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ChangedRoleTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::ChangedRole { TeamMemberEmail = "team_member_email" };

        string expectedTeamMemberEmail = "team_member_email";

        Assert.Equal(expectedTeamMemberEmail, model.TeamMemberEmail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::ChangedRole { TeamMemberEmail = "team_member_email" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::ChangedRole>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::ChangedRole { TeamMemberEmail = "team_member_email" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::ChangedRole>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedTeamMemberEmail = "team_member_email";

        Assert.Equal(expectedTeamMemberEmail, deserialized.TeamMemberEmail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::ChangedRole { TeamMemberEmail = "team_member_email" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::ChangedRole { TeamMemberEmail = "team_member_email" };

        SecurityAuditLogs::ChangedRole copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreatedGroupTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroup { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroup { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::CreatedGroup>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroup { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::CreatedGroup>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroup { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroup { };

        SecurityAuditLogs::CreatedGroup copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreatedGroupInvitationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroupInvitation
        {
            TeamMemberEmail = "team_member_email",
        };

        string expectedTeamMemberEmail = "team_member_email";

        Assert.Equal(expectedTeamMemberEmail, model.TeamMemberEmail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroupInvitation
        {
            TeamMemberEmail = "team_member_email",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::CreatedGroupInvitation>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroupInvitation
        {
            TeamMemberEmail = "team_member_email",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::CreatedGroupInvitation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedTeamMemberEmail = "team_member_email";

        Assert.Equal(expectedTeamMemberEmail, deserialized.TeamMemberEmail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroupInvitation
        {
            TeamMemberEmail = "team_member_email",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::CreatedGroupInvitation
        {
            TeamMemberEmail = "team_member_email",
        };

        SecurityAuditLogs::CreatedGroupInvitation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreatedOAuthConnectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::CreatedOAuthConnection { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::CreatedOAuthConnection { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::CreatedOAuthConnection>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::CreatedOAuthConnection { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::CreatedOAuthConnection>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::CreatedOAuthConnection { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::CreatedOAuthConnection { };

        SecurityAuditLogs::CreatedOAuthConnection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreatedProductionApiKeyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::CreatedProductionApiKey { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::CreatedProductionApiKey { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::CreatedProductionApiKey>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::CreatedProductionApiKey { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::CreatedProductionApiKey>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::CreatedProductionApiKey { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::CreatedProductionApiKey { };

        SecurityAuditLogs::CreatedProductionApiKey copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DeactivatedOAuthConnectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DeactivatedOAuthConnection { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DeactivatedOAuthConnection { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::DeactivatedOAuthConnection>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::DeactivatedOAuthConnection { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::DeactivatedOAuthConnection>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::DeactivatedOAuthConnection { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::DeactivatedOAuthConnection { };

        SecurityAuditLogs::DeactivatedOAuthConnection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DeletedProductionApiKeyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DeletedProductionApiKey { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DeletedProductionApiKey { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::DeletedProductionApiKey>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::DeletedProductionApiKey { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::DeletedProductionApiKey>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::DeletedProductionApiKey { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::DeletedProductionApiKey { };

        SecurityAuditLogs::DeletedProductionApiKey copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DisabledApiTransferApprovalsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DisabledApiTransferApprovals
        {
            ProgramID = "program_id",
        };

        string expectedProgramID = "program_id";

        Assert.Equal(expectedProgramID, model.ProgramID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DisabledApiTransferApprovals
        {
            ProgramID = "program_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::DisabledApiTransferApprovals>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::DisabledApiTransferApprovals
        {
            ProgramID = "program_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::DisabledApiTransferApprovals>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedProgramID = "program_id";

        Assert.Equal(expectedProgramID, deserialized.ProgramID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::DisabledApiTransferApprovals
        {
            ProgramID = "program_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::DisabledApiTransferApprovals
        {
            ProgramID = "program_id",
        };

        SecurityAuditLogs::DisabledApiTransferApprovals copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DisabledDashboardTransferApprovalsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DisabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        string expectedProgramID = "program_id";

        Assert.Equal(expectedProgramID, model.ProgramID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DisabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::DisabledDashboardTransferApprovals>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::DisabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::DisabledDashboardTransferApprovals>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedProgramID = "program_id";

        Assert.Equal(expectedProgramID, deserialized.ProgramID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::DisabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::DisabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        SecurityAuditLogs::DisabledDashboardTransferApprovals copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DisabledMultifactorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DisabledMultifactor { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::DisabledMultifactor { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::DisabledMultifactor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::DisabledMultifactor { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::DisabledMultifactor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::DisabledMultifactor { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::DisabledMultifactor { };

        SecurityAuditLogs::DisabledMultifactor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EnabledApiTransferApprovalsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::EnabledApiTransferApprovals { ProgramID = "program_id" };

        string expectedProgramID = "program_id";

        Assert.Equal(expectedProgramID, model.ProgramID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::EnabledApiTransferApprovals { ProgramID = "program_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::EnabledApiTransferApprovals>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::EnabledApiTransferApprovals { ProgramID = "program_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::EnabledApiTransferApprovals>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedProgramID = "program_id";

        Assert.Equal(expectedProgramID, deserialized.ProgramID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::EnabledApiTransferApprovals { ProgramID = "program_id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::EnabledApiTransferApprovals { ProgramID = "program_id" };

        SecurityAuditLogs::EnabledApiTransferApprovals copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EnabledDashboardTransferApprovalsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::EnabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        string expectedProgramID = "program_id";

        Assert.Equal(expectedProgramID, model.ProgramID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::EnabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::EnabledDashboardTransferApprovals>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::EnabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::EnabledDashboardTransferApprovals>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedProgramID = "program_id";

        Assert.Equal(expectedProgramID, deserialized.ProgramID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::EnabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::EnabledDashboardTransferApprovals
        {
            ProgramID = "program_id",
        };

        SecurityAuditLogs::EnabledDashboardTransferApprovals copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EnabledMultifactorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::EnabledMultifactor { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::EnabledMultifactor { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::EnabledMultifactor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::EnabledMultifactor { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::EnabledMultifactor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::EnabledMultifactor { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::EnabledMultifactor { };

        SecurityAuditLogs::EnabledMultifactor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class JoinedGroupTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::JoinedGroup { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::JoinedGroup { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::JoinedGroup>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::JoinedGroup { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::JoinedGroup>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::JoinedGroup { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::JoinedGroup { };

        SecurityAuditLogs::JoinedGroup copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LeftGroupTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::LeftGroup { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::LeftGroup { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::LeftGroup>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::LeftGroup { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::LeftGroup>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::LeftGroup { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::LeftGroup { };

        SecurityAuditLogs::LeftGroup copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RemovedUserTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::RemovedUser { TeamMemberEmail = "team_member_email" };

        string expectedTeamMemberEmail = "team_member_email";

        Assert.Equal(expectedTeamMemberEmail, model.TeamMemberEmail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::RemovedUser { TeamMemberEmail = "team_member_email" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::RemovedUser>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::RemovedUser { TeamMemberEmail = "team_member_email" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::RemovedUser>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedTeamMemberEmail = "team_member_email";

        Assert.Equal(expectedTeamMemberEmail, deserialized.TeamMemberEmail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::RemovedUser { TeamMemberEmail = "team_member_email" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::RemovedUser { TeamMemberEmail = "team_member_email" };

        SecurityAuditLogs::RemovedUser copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransferredGroupOwnershipTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::TransferredGroupOwnership
        {
            TeamMemberEmail = "team_member_email",
        };

        string expectedTeamMemberEmail = "team_member_email";

        Assert.Equal(expectedTeamMemberEmail, model.TeamMemberEmail);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::TransferredGroupOwnership
        {
            TeamMemberEmail = "team_member_email",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::TransferredGroupOwnership>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::TransferredGroupOwnership
        {
            TeamMemberEmail = "team_member_email",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::TransferredGroupOwnership>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedTeamMemberEmail = "team_member_email";

        Assert.Equal(expectedTeamMemberEmail, deserialized.TeamMemberEmail);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::TransferredGroupOwnership
        {
            TeamMemberEmail = "team_member_email",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::TransferredGroupOwnership
        {
            TeamMemberEmail = "team_member_email",
        };

        SecurityAuditLogs::TransferredGroupOwnership copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UpdatedProductionApiKeyAllowedIPAddressesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses { };
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses { };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses { };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses { };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses { };

        SecurityAuditLogs::UpdatedProductionApiKeyAllowedIPAddresses copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::Actor
        {
            Category = SecurityAuditLogs::ActorCategory.User,
            User = new("email"),
        };

        ApiEnum<string, SecurityAuditLogs::ActorCategory> expectedCategory =
            SecurityAuditLogs::ActorCategory.User;
        SecurityAuditLogs::User expectedUser = new("email");

        Assert.Equal(expectedCategory, model.Category);
        Assert.Equal(expectedUser, model.User);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::Actor
        {
            Category = SecurityAuditLogs::ActorCategory.User,
            User = new("email"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::Actor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::Actor
        {
            Category = SecurityAuditLogs::ActorCategory.User,
            User = new("email"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::Actor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, SecurityAuditLogs::ActorCategory> expectedCategory =
            SecurityAuditLogs::ActorCategory.User;
        SecurityAuditLogs::User expectedUser = new("email");

        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.Equal(expectedUser, deserialized.User);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::Actor
        {
            Category = SecurityAuditLogs::ActorCategory.User,
            User = new("email"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::Actor
        {
            Category = SecurityAuditLogs::ActorCategory.User,
            User = new("email"),
        };

        SecurityAuditLogs::Actor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ActorCategoryTest : TestBase
{
    [Theory]
    [InlineData(SecurityAuditLogs::ActorCategory.User)]
    public void Validation_Works(SecurityAuditLogs::ActorCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SecurityAuditLogs::ActorCategory> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::ActorCategory>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SecurityAuditLogs::ActorCategory.User)]
    public void SerializationRoundtrip_Works(SecurityAuditLogs::ActorCategory rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SecurityAuditLogs::ActorCategory> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SecurityAuditLogs::ActorCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::ActorCategory>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SecurityAuditLogs::ActorCategory>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class UserTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::User { Email = "email" };

        string expectedEmail = "email";

        Assert.Equal(expectedEmail, model.Email);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityAuditLogs::User { Email = "email" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::User>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityAuditLogs::User { Email = "email" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityAuditLogs::User>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedEmail = "email";

        Assert.Equal(expectedEmail, deserialized.Email);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityAuditLogs::User { Email = "email" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityAuditLogs::User { Email = "email" };

        SecurityAuditLogs::User copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TypeTest : TestBase
{
    [Theory]
    [InlineData(SecurityAuditLogs::Type.SecurityAuditLog)]
    public void Validation_Works(SecurityAuditLogs::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SecurityAuditLogs::Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<IncreaseInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SecurityAuditLogs::Type.SecurityAuditLog)]
    public void SerializationRoundtrip_Works(SecurityAuditLogs::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SecurityAuditLogs::Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SecurityAuditLogs::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
