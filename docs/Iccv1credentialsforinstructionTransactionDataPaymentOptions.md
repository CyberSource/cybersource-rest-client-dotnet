# CyberSource.Model.Iccv1credentialsforinstructionTransactionDataPaymentOptions
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DynamicDataType** | **string** | (Optional) Type of dynamic data required on the payment credentials.   Possible values:   - &#x60;CARD_APPLICATION_CRYPTOGRAM_SHORT_FORM&#x60; (Default)   - &#x60;DYNAMIC_CARD_SECURITY_CODE&#x60;   - &#x60;NONE&#x60;  | [optional] 
**EncryptionOverride** | **bool?** | (Optional) When true, return the payment credentials as a signed-but-not-encrypted payload even if a merchant encryption key is configured. Default false. | [optional] [default to false]

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

