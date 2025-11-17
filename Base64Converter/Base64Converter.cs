public static class Base64Converter
{
    // Accepts unpadded base64url (RFC 4648) with '-' and '_' and optional padding omission.
    // Returns false if input isn't valid or doesn't decode to 16 bytes.
    public static bool TryParseBase64UrlGuid(ReadOnlySpan<char> base64Url, out Guid guid)
    {
        guid = default;

        // Base64url to base64: replace '-'->'+' and '_'->'/' and add '=' padding
        int len = base64Url.Length;
        if (len == 0) return false;

        // Base64 length must be divisible by 4 after padding
        int mod = len & 3; // len % 4
        int pad = mod == 0 ? 0 : (4 - mod);

        // Prepare a stack char buffer for normalized base64 (with padding)
        Span<char> base64 = stackalloc char[len + pad];

        for (int i = 0; i < len; i++)
        {
            char c = base64Url[i];
            if (c == '-') c = '+';
            else if (c == '_') c = '/';
            // Allow A–Z, a–z, 0–9, '+', '/', '=' (though '=' shouldn't appear in url variant)
            else if (!IsValidBase64Char(c))
                return false;

            base64[i] = c;
        }

        // Add '=' padding if needed
        for (int i = 0; i < pad; i++)
            base64[len + i] = '=';

        // Decode directly into a 16-byte stack buffer
        Span<byte> bytes = stackalloc byte[16];

        // Convert.TryFromBase64Chars can decode into our buffer; it returns false on invalid data.
        if (!Convert.TryFromBase64Chars(base64, bytes, out int bytesWritten))
            return false;

        // For a GUID, we must have exactly 16 bytes
        if (bytesWritten != 16)
            return false;

        guid = new Guid(bytes);
        return true;
    }

    private static bool IsValidBase64Char(char c)
    {
        // Accept standard base64 alphabet; '=' only allowed if present (rare in url variant)
        if ((c >= 'A' && c <= 'Z') ||
            (c >= 'a' && c <= 'z') ||
            (c >= '0' && c <= '9') ||
            c == '+' || c == '/' || c == '=')
        {
            return true;
        }
        return false;
    }
}
