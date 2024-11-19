namespace VDM.Storage
{

    using VDM.Settings;

    /// <summary>
    /// Utility class that provides methods to get the appropriate storage integration object based on project settings.
    /// </summary>
    public static class StorageUtils
    {

        /// <summary>
        /// Retrieves the storage integration object (file-based or database-based) based on the storage type specified in the project settings.
        /// </summary>
        /// <param name="settings">The project settings containing the storage type configuration.</param>
        /// <returns>An implementation of <see cref="IStorageIntegration"/> based on the specified storage type.</returns>
        /// <exception cref="StorageIntegrationException">Thrown if the specified storage type is not supported.</exception>
        public static IStorageIntegration GetStorageObject(VaultProjectSettings settings)
        {
            switch (settings.storageType)
            {
                /* If using File. */
                case StorageIntegration.File:
                    return new File();

                /* If selection not supported. */
                default:
                    throw new StorageIntegrationException($"{settings.storageType} is not a supported Storage Integration.");
            }
        }
    }
}