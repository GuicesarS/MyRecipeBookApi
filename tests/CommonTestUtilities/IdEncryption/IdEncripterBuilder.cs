using Sqids;

namespace CommonTestUtilities.IdEncryption;

public class IdEncripterBuilder
{
    public static SqidsEncoder<long>Build()
    {
        return new SqidsEncoder<long>(new()
        {
            MinLength = 3,
            Alphabet = "plTQWGvD1g3ticOd2CVU8mFZIor45fLEKyb0BSXYjNAkMzP7nu9hsxReaHw6qJ"
        });
    }
}
