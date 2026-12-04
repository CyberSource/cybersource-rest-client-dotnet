# CyberSource.Model.Iccv1instructionsMandates
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MandateId** | **string** | (Required) Unique identifier with in the context of a purchase-intent for the mandate.   Assigned by Partner. Id shall not be reused when a mandate is updated/deleted.   The service does not check for reuse, so your integration must generate a new mandateId for each new or changed mandate.  | 
**PreferredMerchantName** | **string** | (Optional) User merchant preference. | [optional] 
**MerchantCategory** | **string** | (Optional) Merchant category Description. | [optional] 
**MerchantCategoryCode** | **string** | (Optional) Merchant category Code. Once it is checked, it has to be valid merchant category code. Ex:\&quot; 5311\&quot; | [optional] 
**DeclineThreshold** | [**Iccv1instructionsDeclineThreshold**](Iccv1instructionsDeclineThreshold.md) |  | 
**RecurringPaymentInformation** | [**Iccv1instructionsRecurringPaymentInformation**](Iccv1instructionsRecurringPaymentInformation.md) |  | [optional] 
**EffectiveUntilTime** | **string** | (Required) UTC time in Unix epoch seconds, maximum 12 characters. The maximum allowed duration varies by region.   Must be a future time when you initiate or update a purchase intent. If it is in the past, the request is rejected with HTTP 400 and the message \&quot;effectiveUntilTime must be a future time\&quot;; send a future value and retry.   Once this time passes, retrieving payment credentials for the purchase intent returns a DECLINED status; create a new purchase intent.  | 
**Quantity** | **string** | (Optional) Quantity of the product. | [optional] 
**Description** | **string** | (Required) Description of the product. | 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

