# CyberSource.Model.IccTransactionResponsePendingEvents
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | Client Correlation Id used during the tokenization or during FIDO assertion. | 
**InstructionId** | **string** | Transaction identifier. | 
**Status** | **string** | Status of the Retrieve Payment Credentials request. No signedPayload is included for any of these values. When pendingEvents is present, it lists what is outstanding; a DECLINED response may contain only clientCorrelationId, instructionId, and status.   Possible values:   - &#x60;PENDING&#x60; - complete the listed pendingEvents, or re-validate the credential and authentication data (for example, a stale or invalid FIDO value), then call this operation again.   - &#x60;EXPIRED&#x60; - the purchase intent can no longer be used to retrieve credentials. Create a new purchase intent.   - &#x60;CANCELLED&#x60; - the purchase intent can no longer be used to retrieve credentials. Create a new purchase intent.   - &#x60;DECLINED&#x60; - the credential request was declined. If the requested amount exceeds the mandate&#39;s declineThreshold, reduce the amount below the threshold or create a new purchase intent with a higher threshold. If the mandate&#39;s effectiveUntilTime has passed, create a new purchase intent. A DECLINED outcome may alternatively be returned as an error response whose error.reason indicates the decline.  | [optional] 
**PendingEvents** | **List&lt;string&gt;** | Set of pending events. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

