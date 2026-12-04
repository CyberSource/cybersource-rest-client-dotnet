# CyberSource.Model.AgenticCardEnrollmentResponse200
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | Client Correlation Id used during the tokenization or during FIDO assertion. | 
**Status** | **string** | Enrollment status.   Possible values:   - &#x60;ACTIVE&#x60; - enrollment completed. The card is ready to use as a payment reference in subsequent requests.  | [optional] 
**TokenizedCardId** | **string** | Resolved tokenizedCardId when the enroll request used paymentInformation.transientToken. Not present when the request used another payment reference. Use this value as paymentInformation.tokenizedCard.id in subsequent purchase-intent and credential operations. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

