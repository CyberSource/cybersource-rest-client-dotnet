# CyberSource.Model.Iccv1autofillConsumer
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ConsumerId** | **string** | (Required) Reference identifier of the consumer. | 
**EmailAddress** | **string** | (Conditional) Consumer email address. At least one of emailAddress or mobileNumber must be provided when the consumer is being enrolled. | [optional] 
**MobileNumber** | [**Iccv1autofillConsumerMobileNumber**](Iccv1autofillConsumerMobileNumber.md) |  | [optional] 
**CountryCode** | **string** | (Optional) ISO 3166-1 alpha-2 consumer country code. | [optional] 
**LanguageCode** | **string** | (Optional) ISO 639-1 consumer language code. | [optional] 
**ConsumerIdentities** | [**List&lt;Iccv1tokensConsumerIdentity&gt;**](Iccv1tokensConsumerIdentity.md) | (Optional) Consumer identities (one or more), used to identify the consumer during enrollment. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

