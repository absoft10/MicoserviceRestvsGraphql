#nullable enable
using Newtonsoft.Json;

namespace TheDotNetFactory.Framework.ClassLibrary
{
    public class User
    {
        [JsonProperty("Department", Required = Required.Default)]
        public string? Department { get; set; }

        [JsonProperty("Street", Required = Required.Default)]
        public string? Street { get; set; }

        [JsonProperty("PostalCode", Required = Required.Default)]
        public string? PostalCode { get; set; }

        [JsonProperty("Address", Required = Required.Default)]
        public string? Address { get; set; }

        [JsonProperty("Phone", Required = Required.Default)]
        public string? Phone { get; set; }

        [JsonProperty("Alias", Required = Required.Default)]
        public string? Alias { get; set; }

        [JsonProperty("CommunityNickname", Required = Required.Default)]
        public string? CommunityNickname { get; set; }

        [JsonProperty("IsActive", Required = Required.Default)]
        public string? IsActive { get; set; }

        [JsonProperty("TimeZoneSidKey", Required = Required.Default)]
        public string? TimeZoneSidKey { get; set; }

        [JsonProperty("LocaleSidKey", Required = Required.Default)]
        public string? LocaleSidKey { get; set; }

        [JsonProperty("EmailEncodingKey", Required = Required.Default)]
        public string? EmailEncodingKey { get; set; }

        [JsonProperty("ProfileId", Required = Required.Default)]
        public string? ProfileId { get; set; }

        [JsonProperty("UserRoleId", Required = Required.Default)]
        public string? UserRoleId { get; set; }

        [JsonProperty("LanguageLocaleKey", Required = Required.Default)]
        public string? LanguageLocaleKey { get; set; }

        [JsonProperty("ManagerId", Required = Required.Default)]
        public string? ManagerId { get; set; }

        [JsonProperty("LastLoginDate", Required = Required.Default)]
        public string? LastLoginDate { get; set; }

        [JsonProperty("LastPasswordChangeDate", Required = Required.Default)]
        public string? LastPasswordChangeDate { get; set; }

        [JsonProperty("UserPermissionsMarketingUser", Required = Required.Default)]
        public string? UserPermissionsMarketingUser { get; set; }

        [JsonProperty("UserPermissionsOfflineUser", Required = Required.Default)]
        public string? UserPermissionsOfflineUser { get; set; }

        [JsonProperty("UserPermissionsCallCenterAutoLogin", Required = Required.Default)]
        public string? UserPermissionsCallCenterAutoLogin { get; set; }

        [JsonProperty("ContactId", Required = Required.Default)]
        public string? ContactId { get; set; }

        [JsonProperty("AccountId", Required = Required.Default)]
        public string? AccountId { get; set; }

        [JsonProperty("DefaultGroupNotificationFrequency", Required = Required.Default)]
        public string? DefaultGroupNotificationFrequency { get; set; }

        [JsonProperty("UserPermissionsKnowledgeUser", Required = Required.Default)]
        public string? UserPermissionsKnowledgeUser { get; set; }

        [JsonProperty("UserPermissionsLiveAgentUser", Required = Required.Default)]
        public string? UserPermissionsLiveAgentUser { get; set; }

        [JsonProperty("UserPermissionsSupportUser", Required = Required.Default)]
        public string? UserPermissionsSupportUser { get; set; }

        [JsonProperty("DefaultCurrencyIsoCode", Required = Required.Default)]
        public string? DefaultCurrencyIsoCode { get; set; }

        [JsonProperty("CORE_Temporarily_deactivated__cSpecified", Required = Required.Default)]
        public string? CORE_Temporarily_deactivated__cSpecified { get; set; }

        [JsonProperty("CORE_Temporarily_deactivated__c", Required = Required.Default)]
        public string? CORE_Temporarily_deactivated__c { get; set; }

        [JsonProperty("FederationIdentifier", Required = Required.Default)]
        public string? FederationIdentifier { get; set; }

        [JsonProperty("CallCenterId", Required = Required.Default)]
        public string? CallCenterId { get; set; }

        [JsonProperty("do_not_manage_via_empowerID__c", Required = Required.Default)]
        public string? do_not_manage_via_empowerID__c { get; set; }

        [JsonProperty("CX_HasMDMAccess__c", Required = Required.Default)]
        public string? CX_HasMDMAccess__c { get; set; }

        [JsonProperty("Manager_Email_Address__c", Required = Required.Default)]
        public string? Manager_Email_Address__c { get; set; }

        [JsonProperty("Manager_Name__c", Required = Required.Default)]
        public string? Manager_Name__c { get; set; }

        [JsonProperty("UserPermissionsSFContentUser", Required = Required.Default)]
        public string? UserPermissionsSFContentUser { get; set; }

        [JsonProperty("UserPermissionsInteractionUser", Required = Required.Default)]
        public string? UserPermissionsInteractionUser { get; set; }
    }
}
