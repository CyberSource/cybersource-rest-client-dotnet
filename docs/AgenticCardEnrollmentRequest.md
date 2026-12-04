# CyberSource.Model.AgenticCardEnrollmentRequest
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | (Required) Client Correlation Id used during the tokenization or during FIDO assertion. You may reuse a value, but if you do, use the same value consistently across all associated ICC calls. | 
**DeviceInformation** | [**Iccv1tokensEnrollDeviceInformation**](Iccv1tokensEnrollDeviceInformation.md) |  | 
**BuyerInformation** | [**Iccv1tokensBuyerInformation**](Iccv1tokensBuyerInformation.md) |  | 
**BillTo** | [**Iccv1tokensBillTo**](Iccv1tokensBillTo.md) |  | 
**ConsumerIdentity** | [**Iccv1tokensConsumerIdentity**](Iccv1tokensConsumerIdentity.md) |  | 
**PaymentInformation** | [**Iccv1tokensEnrollPaymentInformation**](Iccv1tokensEnrollPaymentInformation.md) |  | 
**EnrollmentReferenceData** | [**Iccv1tokensEnrollmentReferenceData**](Iccv1tokensEnrollmentReferenceData.md) |  | 
**AssuranceData** | [**List&lt;Iccv1tokensAssuranceData&gt;**](Iccv1tokensAssuranceData.md) | (Optional) Assurance data. | [optional] 
**ConsentData** | [**List&lt;Iccv1tokensConsentData&gt;**](Iccv1tokensConsentData.md) | (Optional) Consent data. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

