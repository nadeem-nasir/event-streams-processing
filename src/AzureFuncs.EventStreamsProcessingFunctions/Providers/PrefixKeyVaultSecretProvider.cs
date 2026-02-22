namespace AzureFuncs.EventStreamsProcessingFunctions.Providers;

/// <summary>
/// custom KeyVaultSecretManager that filters and transforms the secrets from Azure Key Vault based on a given prefix
/// and load app configuration values from Azure Key Vault secrets
/// </summary>

public class PrefixKeyVaultSecretProvider(string prefix) : KeyVaultSecretManager
{
    private readonly string _prefix = $"{prefix}--";

    public override bool Load(SecretProperties properties) => properties.Name.StartsWith(_prefix, StringComparison.OrdinalIgnoreCase);

    public override string GetKey(KeyVaultSecret secret) => secret.Name.Trim()[_prefix.Length..].Replace("--", ConfigurationPath.KeyDelimiter);

}
