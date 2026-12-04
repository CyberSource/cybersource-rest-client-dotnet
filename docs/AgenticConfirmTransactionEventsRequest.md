# CyberSource.Model.AgenticConfirmTransactionEventsRequest
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | (Required) Client Correlation Id used during the tokenization or during FIDO assertion. You may reuse a value, but if you do, use the same value consistently across all associated ICC calls. | 
**PaymentInformation** | [**Iccv1tokensPaymentInformation**](Iccv1tokensPaymentInformation.md) |  | 
**ConfirmationData** | [**List&lt;Iccv1instructionsinstructionIdconfirmationsConfirmationData&gt;**](Iccv1instructionsinstructionIdconfirmationsConfirmationData.md) | (Required) Contains Transaction, Order and Payment Confirmation Events. | 
**Agent** | [**Iccv1credentialsforinstructionAgent**](Iccv1credentialsforinstructionAgent.md) |  | [optional] 
**InstructionCompleted** | **bool?** | (Optional) For purchase intents created with Credentials for instruction only. Set to true to mark the purchase intent COMPLETED and prevent further credential retrievals. Ignored for other purchase intents. Optional even for the VIC V2 bundle API, where the instruction was created by /icc/v1/credentials-for-instruction; when omitted or false, the purchase intent stays ACTIVE. Send true only when no further credential retrievals are needed; it also overrides the mandateReferenceData status values. | [optional] 
**MandatesCompleted** | **bool?** | (Optional) For other purchase intents only; ignored for purchase intents created with Credentials for instruction. Set to true to mark all mandates linked to this purchase intent as completed, with your agent treated as the authoritative source for reconciliation. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

