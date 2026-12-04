# CyberSource.Model.AgenticPendingPurchaseIntentResponse202
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | Client Correlation Id used during the tokenization or during FIDO assertion. | 
**InstructionId** | **string** | Unique instruction identifier. | [optional] 
**Status** | **string** | Purchase status.   Possible values:   - &#x60;PENDING&#x60; - authentication or another listed pending event must be completed before the intent can proceed.   - &#x60;INPROGRESS&#x60; - the intent is still being processed. Obtain the current state by calling Retrieve payment credentials; there is no separate status-check operation.   - &#x60;ACTIVE&#x60; - the purchase intent is active and can be used.   - &#x60;COMPLETED&#x60; - the purchase intent has been fulfilled. Do not submit further transactions against it.   - &#x60;EXPIRED&#x60; - the intent is no longer usable. Create a new purchase intent.   - &#x60;CANCELLED&#x60; - the purchase intent was cancelled. Create a new purchase intent if the consumer still wants to make the purchase.  | [optional] 
**PendingEvents** | **List&lt;string&gt;** | List of pending events. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

