# CyberSource.Model.Iccv1instructionsinstructionIdconfirmationsProcessorInformation
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DynamicDataId** | **string** | (Optional) A unique reference ID that represents the dynamic data associated with a transaction. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**TransactionType** | **string** | (Conditional) Type of payment transaction. Required for other purchase intents; ignored for purchase intents created with Credentials for instruction. Purchase intents created with Credentials for instruction are those whose instruction was created by /icc/v1/credentials-for-instruction (the VIC V2 bundle API), which has no transaction type.   Possible values:   - &#39;PURCHASE&#39;   - &#39;AUTHORIZATION&#39;   - &#39;CAPTURE&#39;   - &#39;REFUND&#39;   - &#39;REVERSAL&#39;   - &#39;VERIFICATION&#39;   - &#39;CHARGEBACK&#39;   - &#39;FRAUD&#39;  | [optional] 
**TransactionStatus** | **string** | (Required) Status of payment transaction   Possible values:   - &#39;APPROVED&#39;   - &#39;DECLINED&#39;   - &#39;PENDING&#39;   - &#39;ERROR&#39;   - &#39;CANCELLED&#39;    For purchase intents created with Credentials for instruction, only &#x60;APPROVED&#x60;, &#x60;DECLINED&#x60;, and &#x60;CANCELLED&#x60; are accepted.  | 
**ResponseCode** | **string** | (Optional) 2 Digit Response code sent directly from the payment processor. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**TransactionTimestamp** | **string** | (Required) Date and time of the transaction (UTC time in Epoch format) | 
**ApprovalCode** | **string** | (Optional) Authorization code. Returned when the processor returns this value. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**RetrievalReferenceNumber** | **string** | (Optional) Unique number to identify the transaction. It is used with other data elements to identify and track all messages related to a transaction. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**SystemTraceAuditNumber** | **string** | (Optional) System Trace Audit Number. Audit number assigned by the payment network. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**AcquirerReferenceNumber** | **string** | (Optional) Acquirer Reference Number. Reference number assigned by the acquirer. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**AmountDetail** | [**IccAmountDetail**](IccAmountDetail.md) |  | [optional] 
**EntryMode** | **string** | (Optional) Method of entering payment card information   Possible values:     - &#39;EMV&#39;   - &#39;CONTACTLESS&#39;   - &#39;MANUAL&#39;   - &#39;ECOMMERCE&#39;   - &#39;WALLET&#39;    Ignored for purchase intents created with Credentials for instruction.  | [optional] 
**PaymentInstrument** | [**IccPaymentInstrument**](IccPaymentInstrument.md) |  | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

