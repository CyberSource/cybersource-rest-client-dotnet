# CyberSource.Model.Iccv1tokensDeviceInformationDeviceData
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | (Required) Type of device being used. This is a free-text field; the following are example values, not an exhaustive enumeration.   Channel labels such as PC, H5, or APP are not device types and should not be sent here.   Describe the physical device instead (for example, Stationary Computer, Laptop, or Mobile Phone).   Example values are:   - Mobile Phone - Tablet - Laptop - Personal Assistant - Connected Auto - Home Appliance - Wearable - Stationary Computer - E-Reader - Handheld Gaming Devices - Other  | 
**Manufacturer** | **string** | (Optional) Manufacturer of the device. | [optional] 
**Brand** | **string** | (Required) Brand name of the device. | 
**Model** | **string** | (Optional) Specific model of the device. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

