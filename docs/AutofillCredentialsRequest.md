# CyberSource.Model.AutofillCredentialsRequest
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | (Required) Client Correlation Id used during the tokenization or during FIDO assertion. You may reuse a value, but if you do, use the same value consistently across all associated ICC calls. | 
**AgentId** | **string** | (Optional) Visa agent identifier, the agent&#39;s 11-digit Token Requestor ID. When omitted, the Token Requestor ID configured for your client is used. If you are using an open-source agent (OSA), set agentId to 11111111111. | [optional] 
**PaymentInformation** | [**Iccv1tokensPaymentInformation**](Iccv1tokensPaymentInformation.md) |  | [optional] 
**DeviceInformation** | [**Iccv1tokensDeviceInformation**](Iccv1tokensDeviceInformation.md) |  | 
**BuyerInformation** | [**Iccv1tokensBuyerInformation**](Iccv1tokensBuyerInformation.md) |  | [optional] 
**Consumer** | [**Iccv1autofillConsumer**](Iccv1autofillConsumer.md) |  | [optional] 
**TokenizedCard** | [**IccTokenizedCard**](IccTokenizedCard.md) |  | [optional] 
**AssuranceData** | [**List&lt;Iccv1tokensAssuranceData&gt;**](Iccv1tokensAssuranceData.md) | (Required) Assurance data. | 
**TransactionData** | [**Iccv1autofillTransactionData**](Iccv1autofillTransactionData.md) |  | 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

