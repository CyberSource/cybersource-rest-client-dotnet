# CyberSource.Model.Iccv1instructionsinstructionIdconfirmationsMandateReferenceData
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MandateId** | **string** | (Required) Unique mandate identifier associated with the transaction. | 
**Status** | **string** | (Required) Current status of the mandate.   For purchase intents created with Credentials for instruction, possible values:   - &#x60;ACTIVE&#x60;   - &#x60;COMPLETED&#x60; - set this when transactionStatus is APPROVED and the mandate is fulfilled.  For other purchase intents, possible values:   - &#x60;INPROGRESS&#x60;   - &#x60;PENDING&#x60;   - &#x60;FAILED&#x60;   - &#x60;ONHOLD&#x60;   - &#x60;COMPLETED&#x60;   - &#x60;CANCELED&#x60;  | 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

