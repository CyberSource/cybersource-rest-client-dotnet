# CyberSource.Model.AgenticCreatePurchaseIntentRequest
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | (Required) Client Correlation Id used during the tokenization or during FIDO assertion. You may reuse a value, but if you do, use the same value consistently across all associated ICC calls. | 
**PaymentInformation** | [**Iccv1tokensPaymentInformation**](Iccv1tokensPaymentInformation.md) |  | 
**DeviceInformation** | [**Iccv1tokensDeviceInformation**](Iccv1tokensDeviceInformation.md) |  | 
**AssuranceData** | [**List&lt;Iccv1tokensAssuranceData&gt;**](Iccv1tokensAssuranceData.md) | (Required) At least one entry must be provided. Your integration must populate these values; they are not populated automatically (for example, by the payment iframe). A FIDO (Passkey) assertion is valid for 8 minutes. If it has expired, re-authenticate the consumer with Passkey to obtain a new assertion before calling this operation.  | 
**Mandates** | [**List&lt;Iccv1instructionsMandates&gt;**](Iccv1instructionsMandates.md) | (Required) Mandate data. | 
**BuyerInformation** | [**Iccv1tokensBuyerInformation**](Iccv1tokensBuyerInformation.md) |  | [optional] 
**Consumer** | [**Iccv1autofillConsumer**](Iccv1autofillConsumer.md) |  | [optional] 
**IsRecurring** | **bool?** | (Optional) Indicates whether the transaction is recurring. Default value is false. | [optional] 
**ConsumerPrompt** | **string** | (Optional) Recap - A summary or condensed version of user prompts that leads to the purchase. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

