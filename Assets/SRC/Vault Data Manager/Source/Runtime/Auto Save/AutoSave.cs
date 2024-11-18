namespace VDM
{
    using System.Threading;
    using System.Threading.Tasks;
    using UnityEngine;

    /// <summary>
    /// Manages the auto-save functionality by periodically saving game data to the specified save file.
    /// </summary>
    public class Autosave
    {

        private int interval { get; set; }
        private int saveIndex { get; set; }
        private bool active = false;

        /* Manage task after application close. */
        private CancellationTokenSource source;

        public Autosave(int interval, int saveIndex)
        {
            this.interval = interval;
            this.saveIndex = saveIndex;
            this.source = new CancellationTokenSource();

            /* Subscribe to application quit event to kill Task. */
            Application.quitting += OnApplicationQuit;

            /* Perform Initial Save */
            Vault.Save(autosave: true);
        }

        private async void PerformTask(CancellationToken token)
        {
            try
            {
                while (active == true)
                {
                    await Task.Delay(interval, token);
                    ExecuteAutoSave();
                }
            }
            catch
            {
                return;
            }
        }

        private void ExecuteAutoSave() {
            if (Vault.Settings().isolateAutoSaveFile == true) {
                Vault.Save(autosave: true);
            }
            else
            {
                Vault.Save();
            }
        }

        /// <summary>
        /// Stops the auto-save process.
        /// </summary>
        public void Stop()
        {
            if (active == true) {
                active = false;    
            }
        }

        /// <summary>
        /// Starts the auto-save process if not already active.
        /// </summary>
        public void Start()
        {
            if (active == false)
            {
                active = true;
                PerformTask(source.Token);
            }
        }

        /// <summary>
        /// Returns whether the auto-save process is currently active.
        /// </summary>
        /// <returns>True if auto-save is active, false otherwise.</returns>
        public bool IsActive() { 
            return active; 
        }

        private void OnApplicationQuit()
        {
            source.Cancel();
        }
    }
}
