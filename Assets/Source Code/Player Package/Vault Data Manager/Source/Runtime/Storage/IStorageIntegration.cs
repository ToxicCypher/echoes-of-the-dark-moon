namespace VDM.Storage
{

    /// <summary>
    /// Interface that defines methods for integrating storage solutions to handle game data read, write, delete, and copy operations.
    /// </summary>
    public interface IStorageIntegration
    {
        /// <summary>
        /// Writes the provided data to the specified index in the storage system.
        /// </summary>
        /// <param name="data">The data to be written.</param>
        /// <param name="index">The index or location in storage where the data will be saved.</param>
        public void Write(DataEntity data, int index) { }

        /// <summary>
        /// Reads and retrieves the data stored at the specified index.
        /// </summary>
        /// <param name="index">The index or location in storage from which the data will be read.</param>
        /// <returns>The retrieved <see cref="DataEntity"/> object from the storage.</returns>
        public DataEntity Read(int index) { return null; }

        /// <summary>
        /// Deletes the data stored at the specified index.
        /// </summary>
        /// <param name="index">The index or location in storage where the data will be deleted.</param>
        public void Delete(int index) {}

        /// <summary>
        /// Copies data from one storage index to another.
        /// </summary>
        /// <param name="from">The source index from which to copy the data.</param>
        /// <param name="to">The target index to which the data will be copied.</param>
        public void Copy(int from, int to) { }
    }
}