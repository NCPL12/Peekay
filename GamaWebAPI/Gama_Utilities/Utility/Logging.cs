using System;
using System.Collections.Generic;
using System.Text;

namespace Gama_Utilities.Utility
{
    public static class Logging
    {
        public static string GetFullException(Exception ex)
        {
            StringBuilder fullException = new StringBuilder();

            fullException.Append(ex.Message);
            Exception inner = ex.InnerException;
            while (inner != null)
            {
                fullException.Append(Environment.NewLine);
                fullException.Append(inner.Message);
                inner = inner.InnerException;
            }

            fullException.Append(Environment.NewLine);
            fullException.Append("StackTrace : " + ex.StackTrace);

            return fullException.ToString();
        }
    }
}
