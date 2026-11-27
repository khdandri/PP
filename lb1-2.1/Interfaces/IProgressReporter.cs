using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace lb1.Interfaces
{
    public interface IProgressReporter
    {
        void ReportProgress(int percentage);
    }
}
