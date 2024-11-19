namespace VDM.Environment
{

    [System.Serializable]
    public class VaultEnvironment
    {
        public bool verifiedConnection { get; set; }
        public bool awaitingSaveDataTranscriptionOrRegeneration { get; set; }
        public bool awaitingClassGeneration { get; set; }
        public string previousNodeConfig { get; set; }

        public VaultEnvironment(bool verifiedConnection = false, bool awaitingClassGeneration = false, bool awaitingSaveDataTranscriptionOrRegeneration = false, string previousNodeConfig = null)
        {
            this.verifiedConnection = verifiedConnection;
            this.awaitingClassGeneration = awaitingClassGeneration;
            this.awaitingSaveDataTranscriptionOrRegeneration = awaitingSaveDataTranscriptionOrRegeneration;
            this.previousNodeConfig = previousNodeConfig;
        }
    }
}