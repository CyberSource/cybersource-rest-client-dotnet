# CyberSource.Model.Iccv1instructionsinstructionIdcredentialsPaymentOptions
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DpaDynamicDataTtlMinutes** | **string** | (Optional) Requested \&quot;Time to Live\&quot; (expiry period) of the Dynamic Data, specified in minutes. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**DynamicDataType** | **string** | (Optional) Type of Dynamic Data required in the payload   Possible values:     - &#x60;TAVV&#x60;   - &#x60;DAVV&#x60;   - &#x60;NONE&#x60;    For purchase intents created with Credentials for instruction, this field also accepts &#x60;CARD_APPLICATION_CRYPTOGRAM_SHORT_FORM&#x60; (equivalent to &#x60;TAVV&#x60;) and &#x60;DYNAMIC_CARD_SECURITY_CODE&#x60; (equivalent to &#x60;DAVV&#x60;).  | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

