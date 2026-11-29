using DotNetExtensions.Collections;

namespace DotNetExtensions.Tests.Collections;

public class DictionaryExtensionsTests
{
    [Test]
    public async Task GetOrAdd_NewKey_AddsAndReturnsValue()
    {
        // Arrange
        Dictionary<string, int> dictionary = [];
        const string key = "newKey";
        const int valueToAdd = 42;

        // Act
        var result = dictionary.GetOrAdd(key, valueToAdd);

        // Assert
        using var _ = Assert.Multiple();
        await Assert.That(dictionary).ContainsKeyWithValue(key, valueToAdd);
        await Assert.That(result).IsEqualTo(valueToAdd);
    }

    [Test]
    public async Task GetOrAdd_ExistingKey_ReturnsExistingValue()
    {
        // Arrange
        const string key = "existingKey";
        const int value = 100;
        var dictionary = new Dictionary<string, int> { { key, value } };

        // Act
        var result = dictionary.GetOrAdd(key, 42);

        // Assert
        using var _ = Assert.Multiple();
        await Assert.That(dictionary).ContainsKeyWithValue(key, value);
        await Assert.That(result).IsEqualTo(value);
    }

    [Test]
    public async Task TryUpdate_ExistingKey_UpdatesValueAndReturnsTrue()
    {
        // Arrange
        const string key = "existingKey";
        const int newValue = 200;
        var dictionary = new Dictionary<string, int> { { key, 100 } };

        // Act
        var result = dictionary.TryUpdate(key, newValue);

        // Assert
        using var _ = Assert.Multiple();
        await Assert.That(dictionary).ContainsKeyWithValue(key, newValue);
        await Assert.That(result).IsTrue();
    }

    [Test]
    public async Task TryUpdate_NonExistingKey_ReturnsFalseAndDoesNotAdd()
    {
        // Arrange
        var dictionary = new Dictionary<string, int>();
        const string key = "nonExistingKey";
        const int value = 42;

        // Act
        var result = dictionary.TryUpdate(key, value);

        // Assert
        await Assert.That(dictionary).DoesNotContainKey(key);
        await Assert.That(result).IsFalse();
    }
}