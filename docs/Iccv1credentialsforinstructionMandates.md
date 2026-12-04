# CyberSource.Model.Iccv1credentialsforinstructionMandates
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MandateId** | **string** | (Required) Unique identifier for this mandate within this request. Generate a new mandateId for each new or changed mandate; do not reuse one. | 
**PreferredMerchantName** | **string** | (Optional) User merchant preference. | [optional] 
**MerchantCategory** | **string** | (Optional) Merchant category description. | [optional] 
**DeclineThreshold** | [**Iccv1instructionsDeclineThreshold**](Iccv1instructionsDeclineThreshold.md) |  | 
**RecurringPaymentInformation** | [**Iccv1instructionsRecurringPaymentInformation**](Iccv1instructionsRecurringPaymentInformation.md) |  | [optional] 
**EffectiveUntilTime** | **string** | (Required) UTC time in Unix epoch seconds, maximum 12 characters. The maximum allowed duration varies by region.   Must be a future time. If it is in the past, the request is rejected with HTTP 400 and the message \&quot;effectiveUntilTime must be a future time\&quot;; send a future value and retry.  | 
**Quantity** | **string** | (Optional) Quantity of the product. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

