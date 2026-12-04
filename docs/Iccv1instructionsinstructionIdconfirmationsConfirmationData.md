# CyberSource.Model.Iccv1instructionsinstructionIdconfirmationsConfirmationData
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientReferenceInformation** | [**Iccv1instructionsinstructionIdcredentialsClientReferenceInformation**](Iccv1instructionsinstructionIdcredentialsClientReferenceInformation.md) |  | 
**MandateReferenceData** | [**List&lt;Iccv1instructionsinstructionIdconfirmationsMandateReferenceData&gt;**](Iccv1instructionsinstructionIdconfirmationsMandateReferenceData.md) | (Conditional) Required with exactly one entry for purchase intents created with Credentials for instruction; optional for other purchase intents.  | [optional] 
**EncryptedPurchaseData** | **string** | (Optional) For purchase intents created with Credentials for instruction only. Order and shipping data in JWE form; decrypted only in the event of a dispute. Optional even for the VIC V2 bundle API, where the instruction was created by /icc/v1/credentials-for-instruction; send it when you want the order and shipping details kept on record for dispute resolution. | [optional] 
**OrderInformation** | [**Iccv1instructionsinstructionIdconfirmationsOrderInformation**](Iccv1instructionsinstructionIdconfirmationsOrderInformation.md) |  | [optional] 
**MerchantInformation** | [**Iccv1instructionsinstructionIdconfirmationsMerchantInformation**](Iccv1instructionsinstructionIdconfirmationsMerchantInformation.md) |  | [optional] 
**ProcessorInformation** | [**Iccv1instructionsinstructionIdconfirmationsProcessorInformation**](Iccv1instructionsinstructionIdconfirmationsProcessorInformation.md) |  | 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

