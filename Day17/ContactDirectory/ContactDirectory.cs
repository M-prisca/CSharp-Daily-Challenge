using System;
using System.Collections.Generic;

public class ContactDirectory
{
    private readonly Dictionary<string, string> _contacts =
        new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase
        );

    public bool AddContact(string name, string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        return _contacts.TryAdd(name, phoneNumber);
    }

    public bool TryGetPhoneNumber(string name, out string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (_contacts.TryGetValue(name, out string? foundPhoneNumber))
        {
            phoneNumber = foundPhoneNumber;
            return true;
        }

        phoneNumber = string.Empty;
        return false;
    }

    public bool RemoveContact(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return _contacts.Remove(name);
    }

    public int Count => _contacts.Count;
}