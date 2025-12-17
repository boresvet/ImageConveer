using System;
using System.Collections.Concurrent;
using System.Data.SqlClient;
using System.Threading;

namespace ImageConvert
{
    public class InputScalesTread
    {
        private readonly CircularBuffer<ScaleClass> _scalesQueue = new CircularBuffer<ScaleClass>();
        private readonly string _connStr = "YOUR_POSTGRES_CONNECTION_STRING";


    }
}