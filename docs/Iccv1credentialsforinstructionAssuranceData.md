# CyberSource.Model.Iccv1credentialsforinstructionAssuranceData
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**VerificationType** | **string** | (Optional) Type of the verification data.   Possible values:   - &#x60;CARDHOLDER&#x60; (Default)   - &#x60;DEVICE&#x60;  | [optional] 
**VerificationEntity** | **string** | (Required) Entity that performed the verification.   Possible values:   - &#x60;10&#x60; - Visa   - &#x60;20&#x60; - the wallet provider   - &#x60;30&#x60; - the agent   - &#x60;40&#x60; - the agent enabler  | 
**VerificationEvents** | **List&lt;string&gt;** | (Optional) Event where the verification occurred.   Possible values:   - &#x60;01&#x60; - Payment transaction   - &#x60;02&#x60; - Add card/Card enrollment   - &#x60;03&#x60; - Profile access   - &#x60;04&#x60; - Account verification  | [optional] 
**VerificationMethod** | **string** | (Required) Method of the verification.   Possible values:   - &#x60;02&#x60; - App-based authentication   - &#x60;04&#x60; - One-time passcode   - &#x60;21&#x60; - Visa Token Service step-up: Device binding   - &#x60;22&#x60; - Visa Token Service step-up: Cardholder verification   - &#x60;23&#x60; - FIDO2  | 
**VerificationResults** | **string** | (Required) Result of the verification.   Possible values:   - &#x60;01&#x60; - Verified   - &#x60;02&#x60; - Not Verified   - &#x60;03&#x60; - Not performed   - &#x60;04&#x60; - Not required   - &#x60;21&#x60; - Not allowed  | 
**VerificationTimestamp** | **string** | (Required) Date and time the verification occurred. UTC time in Unix epoch format. | 
**AuthenticationContext** | [**Iccv1tokensAuthenticationContext**](Iccv1tokensAuthenticationContext.md) |  | [optional] 
**AuthenticatedIdentities** | [**Iccv1tokensAuthenticatedIdentities**](Iccv1tokensAuthenticatedIdentities.md) |  | [optional] 
**AdditionalData** | **string** | (Optional) Additional data related to assurance. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

