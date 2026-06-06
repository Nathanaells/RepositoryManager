# RepositoryManager Test Scenarios

This document describes the test scenarios that can be used to verify the public API of the `Repository` class.

## Scope

The `Repository` class exposes the following public methods:

- `Initialize()`
- `Register(string itemName, string itemContent, int itemType)`
- `Retrieve(string itemName)`
- `GetType(string itemName)`
- `Deregister(string itemName)`

The class depends on:

- `IStorage`
- `IEnumerable<IContentValidator>`

## Test Scenarios

### 1. Register

`Register()` validates the item type, selects an appropriate validator, validates content, and stores the item.

Test scenarios:

- Register a valid JSON item and verify it is stored successfully.
- Register a valid XML item and verify it is stored successfully.
- Register an item with an unsupported `itemType` and verify `InvalidOperationException` is thrown with the message `Unsupported content type.`
- Register an item when no validator matches the content type and verify `InvalidOperationException` is thrown with the message `No validator found for the specified content type.`
- Register an item when the validator returns `false` and verify `InvalidOperationException` is thrown with the message `Validation failed.`
- Register an item whose name already exists in storage and verify `DuplicateItemException` is thrown.

### 2. Retrieve

`Retrieve()` returns the stored content for the specified item name.

Test scenarios:

- Retrieve an existing item and verify the stored content is returned.
- Retrieve a non-existing item and verify `ItemNotFoundException` is thrown.

### 3. GetType

`GetType()` returns the numeric value of the stored content type.

Test scenarios:

- Get the type of an existing item and verify the expected enum value is returned as `int`.
- Get the type of a non-existing item and verify `ItemNotFoundException` is thrown.

### 4. Deregister

`Deregister()` removes an item from storage.

Test scenarios:

- Deregister an existing item and verify it is removed successfully.
- Deregister a non-existing item and verify `ItemNotFoundException` is thrown.

## Suggested Validation Points

When writing unit tests, also verify these behaviors:

- The correct validator is selected using `CanHandle(ContentType)`.
- `Validate(string content)` is called before storing the item.
- Storage receives the expected `RepositoryItem` values: `Name`, `Content`, and `ContentType`.
- Duplicate registration relies on the storage result from `Add()`.

## Example Test Matrix

| Method         | Case                  | Expected Result             |
| -------------- | --------------------- | --------------------------- |
| `Initialize()` | Called once           | No exception                |
| `Register()`   | Unsupported type      | `InvalidOperationException` |
| `Register()`   | No matching validator | `InvalidOperationException` |
| `Register()`   | Validation fails      | `InvalidOperationException` |
| `Register()`   | Duplicate item        | `DuplicateItemException`    |
| `Retrieve()`   | Item exists           | Content returned            |
| `Retrieve()`   | Item missing          | `ItemNotFoundException`     |
| `GetType()`    | Item exists           | Type returned as `int`      |
| `Deregister()` | Item exists           | Item removed                |
| `Deregister()` | Item missing          | `ItemNotFoundException`     |

## Notes

- The repository uses constructor injection for setup, so there is no dedicated initialization behavior beyond object construction.
- `Initialize()` is currently a no-op and can be covered with a simple "does not throw" test if needed.
- `Repository` currently treats a missing item as a `null` result from `IStorage.Get(string itemName)`, so unit tests should use a mock or fake storage that can simulate that case.
- If unit tests are added later, mocks or fakes for `IStorage` and `IContentValidator` will make the scenarios easier to isolate.
