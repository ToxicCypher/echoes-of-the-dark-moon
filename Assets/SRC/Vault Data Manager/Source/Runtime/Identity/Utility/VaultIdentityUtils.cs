namespace VDM.Identity
{
    /* Debug Mode: D1F2FB86-E77B-498D-AE5E-D0FF4829DEC7 */

    using Newtonsoft.Json;
    using System.IO;
    using VDM.Parameters;

    /// <summary>
    /// Provides utility functions for managing and retrieving the vault identity used by the Vault system.
    /// </summary>
    public static class VaultIdentityUtils
    {

        /// <summary>
        /// Initializes the vault identity by creating the configuration directory and vault identity file, if they do not exist.
        /// </summary>
        public static void InitializeVaultIdentity()
        {
            CreateVaultConfigurationDirectory();
            CreateVaultIdentityFile();
        }

        /// <summary>
        /// Retrieves the <see cref="VaultIdentity.identity"/> property from the vault identity file.
        /// </summary>
        /// <returns>The <see cref="VaultIdentity.identity"/> from the vault identity file.</returns>
        public static string GetVaultIdentity()
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_IDENTITY_FILE) == false)
            {
                InitializeVaultIdentity();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_IDENTITY_FILE);
            VaultIdentity vid = JsonConvert.DeserializeObject<VaultIdentity>(config);
            return vid.identity;
        }

        /// <summary>
        /// Creates the vault configuration directory if it does not already exist.
        /// </summary>
        private static void CreateVaultConfigurationDirectory()
        {
            if (Directory.Exists(VaultParameters.PATH_TO_VAULT_CONFIG_DIRECTORY) == false)
            {
                Directory.CreateDirectory(VaultParameters.PATH_TO_VAULT_CONFIG_DIRECTORY);
            }
        }

        /// <summary>
        /// Creates the vault identity file if it does not already exist.
        /// </summary>
        private static void CreateVaultIdentityFile()
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_IDENTITY_FILE) == false)
            {
                File.Create(VaultParameters.PATH_TO_VAULT_IDENTITY_FILE).Close();
                File.WriteAllText(VaultParameters.PATH_TO_VAULT_IDENTITY_FILE, JsonConvert.SerializeObject(new VaultIdentity(), Formatting.Indented));
            }
        }
    }
}