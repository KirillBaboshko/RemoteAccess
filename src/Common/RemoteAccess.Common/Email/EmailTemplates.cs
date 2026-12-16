using System.Resources;

namespace RemoteAccess.Common.Email;

public static class EmailTemplates
{
    public static readonly string EmailConfirmation = Read("EmailConfirmation");

    private static string Read(string name)
    {
        var type = typeof(EmailTemplates);
        var resourceName = $"{type.Namespace}.Templates.{name}.html";
        using var stream = type.Assembly.GetManifestResourceStream(resourceName)
            ?? throw new MissingManifestResourceException(resourceName);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
