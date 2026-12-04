# CyberSource.Model.Iccv1credentialsforinstructionTransactionData
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientReferenceInformation** | [**Iccv1instructionsinstructionIdcredentialsClientReferenceInformation**](Iccv1instructionsinstructionIdcredentialsClientReferenceInformation.md) |  | 
**MandateReferenceData** | [**List&lt;Iccv1credentialsforinstructionTransactionDataMandateReferenceData&gt;**](Iccv1credentialsforinstructionTransactionDataMandateReferenceData.md) | (Required) The single mandate from mandates that this credential draws against. Exactly one entry must be supplied; supplying more than one is rejected with HTTP 400. | 
**OrderInformation** | [**Iccv1credentialsforinstructionTransactionDataOrderInformation**](Iccv1credentialsforinstructionTransactionDataOrderInformation.md) |  | 
**MerchantInformation** | [**Iccv1credentialsforinstructionTransactionDataMerchantInformation**](Iccv1credentialsforinstructionTransactionDataMerchantInformation.md) |  | 
**PaymentOptions** | [**Iccv1credentialsforinstructionTransactionDataPaymentOptions**](Iccv1credentialsforinstructionTransactionDataPaymentOptions.md) |  | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

