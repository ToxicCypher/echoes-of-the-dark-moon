namespace VDM.Environment
{
    using Newtonsoft.Json;
    using System.IO;
    using VDM.Parameters;

    /// <summary>
    /// Provides utility functions for managing the Vault environment configuration file, including
    /// initializing the environment, reading, and updating various configuration properties.
    /// </summary>
    public static class VaultEnvironmentUtils
    {

        private static void InitializeVaultEnvironment()
        {
            CreateVaultConfigurationDirectory();
            CreateVaultEnvironmentFile();
        }

        /// <summary>
        /// Reads the <see cref="VaultEnvironment.verifiedConnection"/> property from the vault environment file.
        /// </summary>
        /// <returns>The value of the <see cref="VaultEnvironment.verifiedConnection"/> property.</returns>
        public static bool GetVerifiedConnection()
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                InitializeVaultEnvironment();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE);
            VaultEnvironment env = JsonConvert.DeserializeObject<VaultEnvironment>(config);
            return env.verifiedConnection;
        }

        /// <summary>
        /// Reads the <see cref="VaultEnvironment.awaitingSaveDataTranscriptionOrRegeneration"/> property from the vault environment file.
        /// </summary>
        /// <returns>The value of the <see cref="VaultEnvironment.awaitingSaveDataTranscriptionOrRegeneration"/> property.</returns>
        public static bool GetAwaitingSaveDataTranscriptionOrRegeneration()
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                InitializeVaultEnvironment();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE);
            VaultEnvironment env = JsonConvert.DeserializeObject<VaultEnvironment>(config);
            return env.awaitingSaveDataTranscriptionOrRegeneration;
        }

        /// <summary>
        /// Reads the <see cref="VaultEnvironment.awaitingClassGeneration"/> property from the vault environment file.
        /// </summary>
        /// <returns>The value of the <see cref="VaultEnvironment.awaitingClassGeneration"/> property.</returns>
        public static bool GetAwaitingClassGeneration()
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                InitializeVaultEnvironment();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE);
            VaultEnvironment env = JsonConvert.DeserializeObject<VaultEnvironment>(config);
            return env.awaitingClassGeneration;
        }

        /// <summary>
        /// Reads the <see cref="VaultEnvironment.previousNodeConfig"/> property from the vault environment file.
        /// </summary>
        /// <returns>The value of the <see cref="VaultEnvironment.previousNodeConfig"/> property.</returns>
        public static string GetPreviousNodeConfig()
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                InitializeVaultEnvironment();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE);
            VaultEnvironment env = JsonConvert.DeserializeObject<VaultEnvironment>(config);
            return env.previousNodeConfig;
        }

        /// <summary>
        /// Updates the <see cref="VaultEnvironment.verifiedConnection"/> property in the vault environment file.
        /// </summary>
        /// <param name="value">The new value for <see cref="VaultEnvironment.verifiedConnection"/>.</param>
        public static void SetVerifiedConnection(bool value)
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                InitializeVaultEnvironment();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE);
            VaultEnvironment env = JsonConvert.DeserializeObject<VaultEnvironment>(config);
            env.verifiedConnection = value;
            config = JsonConvert.SerializeObject(env, Formatting.Indented);
            File.WriteAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE, config);
        }

        /// <summary>
        /// Updates the <see cref="VaultEnvironment.awaitingSaveDataTranscriptionOrRegeneration"/> property in the vault environment file.
        /// </summary>
        /// <param name="value">The new value for <see cref="VaultEnvironment.awaitingSaveDataTranscriptionOrRegeneration"/>.</param>
        public static void SetAwaitingSaveDataTranscriptionOrRegeneration(bool value)
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                InitializeVaultEnvironment();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE);
            VaultEnvironment env = JsonConvert.DeserializeObject<VaultEnvironment>(config);
            env.awaitingSaveDataTranscriptionOrRegeneration = value;
            config = JsonConvert.SerializeObject(env, Formatting.Indented);
            File.WriteAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE, config);
        }

        /// <summary>
        /// Updates the <see cref="VaultEnvironment.awaitingClassGeneration"/> property in the vault environment file.
        /// </summary>
        /// <param name="value">The new value for <see cref="VaultEnvironment.awaitingClassGeneration"/>.</param>
        public static void SetAwaitingClassGeneration(bool value)
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                InitializeVaultEnvironment();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE);
            VaultEnvironment env = JsonConvert.DeserializeObject<VaultEnvironment>(config);
            env.awaitingClassGeneration = value;
            config = JsonConvert.SerializeObject(env, Formatting.Indented);
            File.WriteAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE, config);
        }

        /// <summary>
        /// Updates the <see cref="VaultEnvironment.previousNodeConfig"/> property in the vault environment file.
        /// </summary>
        /// <param name="value">The new value for <see cref="VaultEnvironment.previousNodeConfig"/>.</param>
        public static void SetPreviousNodeConfig(string value)
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                InitializeVaultEnvironment();
            }
            string config = File.ReadAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE);
            VaultEnvironment env = JsonConvert.DeserializeObject<VaultEnvironment>(config);
            env.previousNodeConfig = value;
            config = JsonConvert.SerializeObject(env, Formatting.Indented);
            File.WriteAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE, config);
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
        /// Creates the vault environment file if it does not already exist.
        /// </summary>
        private static void CreateVaultEnvironmentFile()
        {
            if (File.Exists(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE) == false)
            {
                File.Create(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE).Close();
                File.WriteAllText(VaultParameters.PATH_TO_VAULT_ENVIRONMENT_FILE, JsonConvert.SerializeObject(new VaultEnvironment(), Formatting.Indented));
            }
        }
    }
}