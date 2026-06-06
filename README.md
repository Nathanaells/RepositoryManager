# Repository Test Notes

This document outlines the scenarios that should be verified for the `Repository` class.

## Public API

The repository exposes the following operations:

- `Initialize()`
- `Register(string itemName, string itemContent, int itemType)`
- `Retrieve(string itemName)`
- `GetType(string itemName)`
- `Deregister(string itemName)`

The implementation depends on:

- `IStorage`
- `IContentValidator`

---

## Register

The registration flow is responsible for validating the content type, selecting a validator, validating the content, and storing the item.

Things worth testing:

- Registering a valid JSON item.
- Registering a valid XML item.
- Attempting to register an unsupported content type.
- Attempting to register a content type for which no validator is available.
- Handling validator failures.
- Preventing duplicate registrations.

Expected behavior:

- Unsupported content types should result in an `InvalidOperationException`.
- Missing validators should result in an `InvalidOperationException`.
- Validation failures should prevent the item from being stored.
- Existing item names should not be overwritten and should raise a `DuplicateItemException`.

---

## Retrieve

The repository should return the content associated with the specified item name.

Things worth testing:

- Retrieving an existing item.
- Retrieving an item that does not exist.

Expected behavior:

- Existing items return their stored content.
- Missing items raise an `ItemNotFoundException`.

---

## GetType

The repository should return the content type associated with the item.

Things worth testing:

- Reading the type of an existing item.
- Reading the type of a missing item.

Expected behavior:

- Existing items return the correct enum value as an integer.
- Missing items raise an `ItemNotFoundException`.

---

## Deregister

The deregistration flow removes an item from storage.

Things worth testing:

- Removing an existing item.
- Removing an item that does not exist.

Expected behavior:

- Existing items are removed successfully.
- Missing items raise an `ItemNotFoundException`.

---

## Additional Checks

Besides verifying the public API, it may be useful to confirm that:

- The correct validator is selected for the requested content type.
- Validation occurs before the item is stored.
- The storage layer receives the expected item values.
- Duplicate detection relies on the storage result rather than repository-side assumptions.

---

## Notes

The repository is configured through constructor injection, so there is currently no initialization logic beyond object construction.

`Initialize()` is intentionally left empty and only exists to satisfy the required contract.

For unit testing, using fakes or mocks for `IStorage` and `IContentValidator` makes it easier to isolate repository behavior from storage and validation concerns.
