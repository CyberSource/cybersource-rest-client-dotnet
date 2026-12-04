# CyberSource.Model.Iccv1credentialsforinstructionTransactionDataMerchantInformation
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MerchantId** | **string** | (Optional) Identifier of the merchant, when known. | [optional] 
**MerchantName** | **string** | (Required) Merchant name. Required for the Network&#39;s system to facilitate authentication. Maximum length 40 characters. There is no separate merchantDescriptor.name field — provide the merchant name only here. | 
**MerchantDescriptor** | [**IccMerchantDescriptor**](IccMerchantDescriptor.md) |  | 
**DomainName** | **string** | (Optional) Merchant&#39;s top-level domain. | [optional] 
**Language** | **string** | (Optional) Merchant&#39;s preferred locale. For example [\&quot;en_US\&quot;,\&quot;fr_CA\&quot;] — [ISO 639-1 code] [ISO 3166-1 alpha-2 country code]. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

