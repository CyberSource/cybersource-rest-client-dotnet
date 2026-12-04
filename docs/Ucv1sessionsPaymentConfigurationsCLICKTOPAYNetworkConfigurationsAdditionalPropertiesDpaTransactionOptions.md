# CyberSource.Model.Ucv1sessionsPaymentConfigurationsCLICKTOPAYNetworkConfigurationsAdditionalPropertiesDpaTransactionOptions
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AcquirerBIN** | **string** | Acquirer BIN to use for Click to Pay authentication on this network for this transaction, taking precedence over the value in the merchant&#39;s profile. Must be exactly 6 numeric digits.&lt;br&gt;&lt;br&gt;  Optional field. Required if acquirerMerchantId is sent for the same network.  | [optional] 
**AcquirerMerchantId** | **string** | Acquirer-assigned merchant ID to use for Click to Pay authentication on this network for this transaction. Maximum of 35 characters.&lt;br&gt;&lt;br&gt;  Optional field. Required if acquirerBIN is sent for the same network.  | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

