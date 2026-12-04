# CyberSource.Model.AgenticRetrievePaymentCredentialsResponse200TransactionResponseComplete
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | Client Correlation Id used during the tokenization or during FIDO assertion. | 
**InstructionId** | **string** | Instruction identifier. | 
**Status** | **string** | Status of the Retrieve Payment Credentials request.   Possible values:   - &#x60;COMPLETED&#x60; - the signed payload is present and ready for use by the merchant&#39;s payment processor.  | [optional] 
**SignedPayload** | **string** | Signed payload containing the payment credentials. | [optional] 
**Network** | **string** | Card network of the credential. Returned for purchase intents created with Credentials for instruction. | [optional] 
**PanLastFour** | **string** | Last four digits of the card number. Returned for purchase intents created with Credentials for instruction. | [optional] 
**PanExpirationMonth** | **string** | Card expiration month, 2 digits. Returned for purchase intents created with Credentials for instruction. | [optional] 
**PanExpirationYear** | **string** | Card expiration year, 4 digits. Returned for purchase intents created with Credentials for instruction. | [optional] 
**PaymentAccountReference** | **string** | Payment Account Reference, returned when available, for purchase intents created with Credentials for instruction. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

