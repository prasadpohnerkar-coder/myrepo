using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSPractice
{
    /// <summary>
    /// Singleton Pattern Example
    /// </summary>
    public sealed class UploadService
    {
        private UploadService() { }

        private static UploadService _instance;
        private static readonly object _lock = new object();

        public static UploadService Instance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new UploadService();
                    }
                }
            }
            return _instance;
        }

        

    }
}
