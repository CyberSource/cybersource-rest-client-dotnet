# CyberSource.Model.Ucv1sessionsPaymentConfigurationsCLICKTOPAYAuthenticationPreferences
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PayloadRequested** | **string** | Controls whether Click to Pay authentication is performed for this transaction. This is for the use case of Click to Pay performing Authentication only and has no linkage to Payer Authentication or using consumerAuthentication within Unified Checkout Complete Mandate.&lt;br&gt;&lt;br&gt;  This is a transaction-level setting, not per network.&lt;br&gt;&lt;br&gt;  Possible values: - AUTHENTICATED: Click to Pay authentication is processed. Any acquirer overrides in networkConfigurations are applied for the relevant network. - NON_AUTHENTICATED: Click to Pay will not perform Authentication on this transaction. If this value is set but consumerAuthentication&#x3D;3DS is passed, consumerAuthentication will still be processed on this request. Please note that Acquirer override values cannot be sent with this value; the request is rejected with an error.&lt;br&gt;&lt;br&gt;  Optional field.  | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

