using System;
using System.Collections.Generic;
using System.Text;

namespace Cybertivity.Data.Utility
{
    public class LogMsgEventArg : EventArgs
    {
        private string _Message;
        public string message
        {
            get
            {
                return _Message;
            }
            private set
            {
                _Message = value;
            }
        }
        public LogMsgEventArg(string s)
        {
            _Message = s;
        }
    }
}
