# CyberSource.Model.Iccv1credentialsforinstructionAgentSignatureSignatureInput
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Created** | **string** | (Required) UTC Unix epoch seconds when the signature was generated. | 
**KeyId** | **string** | (Required) Identity of the public key used to verify the signature. | 
**Alg** | **string** | (Required) Algorithm used to generate or verify the signature.   Possible values:   - &#x60;Ed25519&#x60;   - &#x60;RS256&#x60;   - &#x60;ES256&#x60;  | 
**Expires** | **string** | (Required) UTC Unix epoch seconds after which the signature is no longer valid. | 
**Nonce** | **string** | (Required) A value unique per request, used to prevent replay. | 
**Tag** | **string** | (Required) Signature purpose. Use the value documented on the operation you are calling.   Possible values:   - &#x60;credential-request&#x60;   - &#x60;confirmation-request&#x60;   - &#x60;cancel-request&#x60;  | 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

